using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
{
    // Controlleren sender kun HTTP-statuskoder tilbage. Fejl- og succesbeskeder defineres i frontend.

    // Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser.
    // Dette følger Dependency Inversion-princippet og gør det muligt at skifte
    // mellem Memory- og MongoDB-implementeringer uden at ændre controlleren.
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IPostalCodeRepository postalCodeRepository;
    private readonly IAdminRepository adminRepository;
    private readonly ITimeSlotRepository timeSlotRepository;


    // Dependency Injection gennem constructoren.
    // Controlleren modtager de afhængigheder, der er registreret i Program.cs.
    public AdminController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository, IAdminRepository adminRepository, ITimeSlotRepository timeSlotRepository)
    {
        // Gemmer de modtagne referencer i instansvariablerne,
        // så de kan anvendes i controllerens metoder.
        this.salesPersonRepository = salesPersonRepository;
        this.postalCodeRepository = postalCodeRepository;
        this.adminRepository = adminRepository;
        this.timeSlotRepository = timeSlotRepository;
    }


    
    /* Henter alle sælgere */
    [HttpGet("salespersons")]
    public ActionResult<List<SalesPerson>> GetAllSalesPersons()
    {
        // Henter alle sælgere gennem repositoriet.
        List<SalesPerson> salesPersons = salesPersonRepository.GetAllSalesPersons();

        // Returnerer 200 OK sammen med listen, som kan være tom.
        return Ok(salesPersons);
    }

    

    /* Opretter en sælger */
    [HttpPost("salespersons")]
    public ActionResult<SalesPerson> CreateSalesPerson(SalesPerson salesPerson)
    {
        // Kontrollerer, om alle påkrævede oplysninger er udfyldt.
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password))
        {
            // Returnerer 400 Bad Request, hvis oplysningerne mangler.
            return BadRequest();
        }

        // Kontrollerer, om sælgerens e-mail indeholder @ og punktum.
        if (!salesPerson.Email.Contains("@") || !salesPerson.Email.Contains("."))
        {
            return BadRequest();
        }

        // Kontrollerer, om e-mailen allerede anvendes af en sælger eller administrator.
        if (salesPersonRepository.GetByEmail(salesPerson.Email) != null || adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            // Returnerer 409 Conflict, hvis e-mailen allerede eksisterer.
            return Conflict();
        }

        // Gemmer den nye sælger gennem repositoriet.
        SalesPerson newSalesPerson = salesPersonRepository.CreateSalesPerson(salesPerson);

        // Returnerer 201 Created sammen med den oprettede sælger
        return StatusCode(201, newSalesPerson);
    }


    
    /* Opdaterer en sælger - Postnummerområdet er valgfrit, da det også kan tildeles gennem AssignPostalCodeArea() */
    [HttpPut("salespersons/{salesPersonId}")]
    public ActionResult UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson, string? postalCodeAreaId = null)
    {
        // Henter den eksisterende sælger ud fra sælgerens Id
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        // Kontrollerer, om sælgeren eksisterer
        if (existingSalesPerson == null)
        {
            return NotFound();
        }

        // Kontrollerer, om alle påkrævede oplysninger er udfyldt
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password))
        {
            return BadRequest();
        }

        // Kontrollerer, om sælgerens e-mail indeholder @ og punktum.
        if (!salesPerson.Email.Contains("@") || !salesPerson.Email.Contains("."))
        {
            return BadRequest();
        }

        // Undersøger, om e-mailen allerede anvendes af en sælger.
        SalesPerson? existingEmail = salesPersonRepository.GetByEmail(salesPerson.Email);

        // Kontrollerer, om e-mailen tilhører en anden sælger eller en administrator.
        if ((existingEmail != null && existingEmail.SalesPerson_Id != salesPersonId) || adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            return Conflict();
        }

        // Opdaterer sælgerens oplysninger gennem repositoriet.
        bool updated = salesPersonRepository.UpdateSalesPerson(salesPersonId, salesPerson);

        // Kontrollerer, om opdateringen lykkedes.
        if (!updated)
        {
            return Conflict();
        }

        // Tildeler kun et postnummerområde, hvis der er modtaget et ID.
        if (!string.IsNullOrEmpty(postalCodeAreaId))
        {
            // Henter postnummerområdet ud fra dets ID.
            PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

            // Kontrollerer, om postnummerområdet eksisterer.
            if (postalCodeArea == null)
            {
                return NotFound();
            }

            // Kontrollerer, om postnummerområdet allerede tilhører en anden sælger.
            if (postalCodeArea.SalesPerson_Id != null && postalCodeArea.SalesPerson_Id != salesPersonId)
            {
                return Conflict();
            }

            // Tildeler postnummerområdet, hvis sælgeren ikke allerede har det.
            if (postalCodeArea.SalesPerson_Id != salesPersonId)
            {
                bool postalCodeUpdated = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, salesPersonId);

                // Kontrollerer, om tildelingen af postnummerområdet lykkedes.
                if (!postalCodeUpdated)
                {
                    return StatusCode(500);
                }
            }
        }

        // Returnerer 200 OK, da sælgerens oplysninger er opdateret.
        return Ok();
    }

    

    /* Sletter en sælger */
    [HttpDelete("salespersons/{salesPersonId}")]
    public ActionResult DeleteSalesPerson(string salesPersonId)
    {
        // Henter den eksisterende sælger ud fra sælgerens Id
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        // Kontrollerer, om sælgeren eksisterer
        if (existingSalesPerson == null)
        {
            return NotFound();
        }
        
        // Henter alle mødetidspunkter tilknyttet sælgeren.
        List<TimeSlot> timeSlots = timeSlotRepository.GetAllTimeSlotsBySalesPerson(salesPersonId);

        // Kontrollerer, om sælgeren har reserverede eller bookede mødetidspunkter, hvor sluttidspunktet endnu ikke er overskredet.
        bool hasActiveTimeSlots = timeSlots.Any(t => 
            (t.TimeSlotStatus == "Reserved" || t.TimeSlotStatus == "Booked") &&
            t.EndTime > DateTime.UtcNow);

        // Forhindrer sletning, indtil de aktive møder er afvist eller annulleret.
        if (hasActiveTimeSlots)
        {
            return Conflict();
        }
        
        // Henter alle postnummerområder, der er tilknyttet sælgeren
        List<PostalCodeArea> salesPersonAreas = postalCodeRepository.GetPostalCodeBySalesPerson(salesPersonId);

        //Frigiver alle postnummerområder tilknyttet sælgeren, vha. RemovePostalCodesBySalesPerson i postalCodeRepositoriet
        postalCodeRepository.RemovePostalCodesBySalesPerson(salesPersonId);
        

        // Sletter sælgeren gennem repositoriet.
        bool deleted = salesPersonRepository.DeleteSalesPerson(salesPersonId);

        // Kontrollerer, om sletningen lykkedes.
        if (!deleted)
        {
            return Conflict();
        }

        // Returnerer 200 OK, da sælgeren er slettet.
        return Ok();
    }


    
    /* Henter alle postnummerområder */
    [HttpGet("postalcodeareas")]
    public ActionResult<List<PostalCodeArea>> GetAllPostalCodeAreas()
    {
        // Henter alle postnummerområder gennem repositoriet.
        List<PostalCodeArea> postalCodeAreas = postalCodeRepository.GetAllPostalCodeAreas();

        // Returnerer 200 OK sammen med listen, som kan være tom.
        return Ok(postalCodeAreas);
    }


    
    /* Opretter et nyt postnummerområde */
    [HttpPost("postalcodeareas")]
    public ActionResult<PostalCodeArea> CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        // Kontrollerer, om alle påkrævede oplysninger er udfyldt.
        if (string.IsNullOrWhiteSpace(postalCodeArea.PostalCode) || string.IsNullOrWhiteSpace(postalCodeArea.CityName))
        {
            return BadRequest();
        }

        // Kontrollerer, at postnummeret består af fire cifre.
        if (postalCodeArea.PostalCode.Length != 4 ||
            !postalCodeArea.PostalCode.All(c => c >= '0' && c <= '9'))
        {
            return BadRequest();
        }

        // Kontrollerer, om postnummeret allerede eksisterer.
        if (postalCodeRepository.GetByPostalCode(postalCodeArea.PostalCode) != null)
        {
            return Conflict();
        }

        // Gemmer det nye postnummerområde gennem repositoriet.
        PostalCodeArea newPostalCodeArea = postalCodeRepository.CreatePostalCodeArea(postalCodeArea);

        // Returnerer 201 Created sammen med det oprettede postnummerområde.
        return StatusCode(201, newPostalCodeArea);
    }


    /* Tildeler et postnummerområde til en sælger */
    [HttpPut("postalcodeareas/{postalCodeAreaId}/salesperson/{salesPersonId}")]
    public ActionResult AssignPostalCodeArea(string postalCodeAreaId, string salesPersonId)
    {
        // Henter postnummerområdet og sælgeren ud fra deres ID'er.
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        // Kontrollerer, om begge objekter eksisterer.
        if (postalCodeArea == null || salesPerson == null)
        {
            return NotFound();
        }

        // Kontrollerer, om postnummerområdet allerede er tildelt sælgeren.
        if (postalCodeArea.SalesPerson_Id == salesPersonId)
        {
            return Ok();
        }

        // Kontrollerer, om postnummerområdet allerede tilhører en anden sælger.
        if (postalCodeArea.SalesPerson_Id != null)
        {
            return Conflict();
        }

        // Tildeler postnummerområdet til sælgeren gennem repositoriet.
        bool assigned = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, salesPersonId);

        // Kontrollerer, om tildelingen lykkedes.
        if (!assigned)
        {
            return Conflict();
        }

        // Returnerer 200 OK, da postnummerområdet er tildelt sælgeren.
        return Ok();
    }

    

    /* Fjerner tilknytningen mellem et postnummerområde og en sælger */
    [HttpDelete("postalcodeareas/{postalCodeAreaId}/salesperson")]
    public ActionResult RemovePostalCodeAreaFromSalesPerson(string postalCodeAreaId)
    {
        // Henter postnummerområdet ud fra dets ID.
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

        // Kontrollerer, om postnummerområdet eksisterer.
        if (postalCodeArea == null)
        {
            return NotFound();
        }

        // Kontrollerer, om postnummerområdet allerede er uden en tilknyttet sælger.
        if (postalCodeArea.SalesPerson_Id == null)
        {
            return Ok();
        }

        // Fjerner referencen til sælgeren ved at sætte SalesPerson_Id til null.
        bool removed = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, null);

        // Kontrollerer, om tilknytningen blev fjernet.
        if (!removed)
        {
            return Conflict();
        }

        // Returnerer 200 OK, da tilknytningen til sælgeren er fjernet.
        return Ok();
    }


    
    /* Sletter et postnummerområde */
    [HttpDelete("postalcodeareas/{postalCodeAreaId}")]
    public ActionResult DeletePostalCodeArea(string postalCodeAreaId)
    {
        // Henter postnummerområdet ud fra dets ID.
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

        // Kontrollerer, om postnummerområdet eksisterer.
        if (postalCodeArea == null)
        {
            return NotFound();
        }

        // Kontrollerer, om postnummerområdet er tilknyttet en sælger.
        if (postalCodeArea.SalesPerson_Id != null)
        {
            return Conflict();
        }

        // Sletter postnummerområdet gennem repositoriet.
        bool deleted = postalCodeRepository.DeletePostalCodeArea(postalCodeAreaId);

        // Kontrollerer, om sletningen lykkedes.
        if (!deleted)
        {
            return Conflict();
        }

        // Returnerer 200 OK, da postnummerområdet er slettet.
        return Ok();
    }
}