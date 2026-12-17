using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
{
    // Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser
    // Dette følger Dependency Inversion-princippet og gør det muligt at skifte mellem Memory- og MongoDB-implementeringer uden at ændre controlleren.
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IPostalCodeRepository postalCodeRepository;
    private readonly IAdminRepository adminRepository;
    private readonly ITimeSlotRepository timeSlotRepository;

    private readonly IMeetingRequestRepository meetingRequestRepository;


    // Dependency Injection gennem constructoren.
    // Controlleren modtager de afhængigheder, der er registreret i Program.cs.
    public AdminController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository, IAdminRepository adminRepository, ITimeSlotRepository timeSlotRepository, IMeetingRequestRepository meetingRequestRepository)
    {
        // Gemmer de modtagne referencer i instansvariablerne,
        // så de kan anvendes i controllerens metoder.
        this.salesPersonRepository = salesPersonRepository;
        this.postalCodeRepository = postalCodeRepository;
        this.adminRepository = adminRepository;
        this.timeSlotRepository = timeSlotRepository;
        this.meetingRequestRepository = meetingRequestRepository;
        
    }


    
    /* Henter alle sælgere */
    // Listen indeholder sælgernes adgangskoder, da SalesPersonWindow bruger dem ved redigering
    // Bruges i AdminPage til at indlæse og opdatere oversigten over virksomhedens sælgere.
    [HttpGet("salespersons")]
    public ActionResult<List<SalesPerson>> GetAllSalesPersons()
    {
        
        // Henter alle sælgere gennem repositoriet
        List<SalesPerson> salesPersons = salesPersonRepository.GetAllSalesPersons();

        // Opretter en tom liste til sælgere uden adgangskoder
        List<SalesPerson> publicSalesPersons = new List<SalesPerson>();

        // Gennemgår alle sælgere i listen
        foreach (SalesPerson salesPerson in salesPersons)
        {
            // Opretter et nyt sælgerobjekt uden adgangskode,
            // så det oprindelige objekt ikke ændres
            SalesPerson publicSalesPerson = new SalesPerson
            {
                SalesPerson_Id = salesPerson.SalesPerson_Id,
                Name = salesPerson.Name,
                Position = salesPerson.Position,
                Email = salesPerson.Email,
                Phone = salesPerson.Phone,
                Region = salesPerson.Region,
                Password = ""
            };

            // Tilføjer det nye sælgerobjekt til listen
            publicSalesPersons.Add(publicSalesPerson);
        }

        return Ok (publicSalesPersons);         
    }

    
    
    /* Opretter en sælger */
    // Bruges i AdminPage til at oprette sælgere
    [HttpPost("salespersons")]
    public ActionResult<SalesPerson> CreateSalesPerson(SalesPerson salesPerson)
    {
        // Kontrollerer, om alle påkrævede oplysninger er udfyldt
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password))
        {
            // Returnerer 400 Bad Request, hvis oplysningerne mangler
            return BadRequest();
        }
            
        // Fjerner mellemrum og gemmer e-mailen med små bogstaver,da LoginPage sender e-mailen med små bogstaver 
        // Ellers kan sælgeren ikke logge ind
        salesPerson.Email = salesPerson.Email.Trim().ToLower();
 
        // Kontrollerer, om sælgerens e-mail indeholder @ og punktum
        if (!salesPerson.Email.Contains("@") || !salesPerson.Email.Contains("."))
        {
            return BadRequest();
        }

        // Kontrollerer, om e-mailen allerede anvendes af en sælger eller administrator
        if (salesPersonRepository.GetByEmail(salesPerson.Email) != null || adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            // Returnerer 409 Conflict, hvis e-mailen allerede eksisterer.
            return Conflict();
        }

        // Gemmer den nye sælger gennem repositoriet
        SalesPerson newSalesPerson = salesPersonRepository.CreateSalesPerson(salesPerson);

        // Returnerer 201 Created sammen med den oprettede sælger
        return StatusCode(201, newSalesPerson);
    }


    
    /* Opdaterer en sælger */
    //Bruges i SalesPersonWindow, når administratoren redigerer en eksisterende sælger
    [HttpPut("salespersons/{salesPersonId}")]
     public ActionResult UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson)

    {
        // Kontrollerer, om sælgeren eksisterer
        if (salesPersonRepository.GetSalesPersonById(salesPersonId) == null)

        {
            return NotFound();
        }
    
        // Kontrollerer, om alle påkrævede oplysninger er udfyldt
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone))
        {
            return BadRequest();
        }

        // Fjerner mellemrum omkring e-mailen og omdanner den til små bogstaver
        salesPerson.Email = salesPerson.Email.Trim().ToLower();

        // Undersøger, om e-mailen allerede anvendes af en sælger
        SalesPerson? existingEmail = salesPersonRepository.GetByEmail(salesPerson.Email);
    
        // Kontrollerer, om e-mailen tilhører en anden sælger eller en administrator
        if ((existingEmail != null && existingEmail.SalesPerson_Id != salesPersonId) ||

            adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            return Conflict();
        }
    
        // Opdaterer sælgerens oplysninger gennem repositoriet
        bool updated = salesPersonRepository.UpdateSalesPerson(salesPersonId, salesPerson);

        // Kontrollerer, om opdateringen lykkedes
        if (!updated)
        {
            return Conflict();
        }
    
        // Returnerer 200 OK, da sælgerens oplysninger er opdateret
        return Ok();
    }
 

    

    /* Sletter en sælger */
    // Bruges i SalesPersonWindow, når administratoren sletter en eksisterende sælger.
    [HttpDelete("salespersons/{salesPersonId}")]
    public ActionResult DeleteSalesPerson(string salesPersonId)
    {
        // Kontrollerer, om sælgeren eksisterer
        if (salesPersonRepository.GetSalesPersonById(salesPersonId) == null)
        {
            return NotFound();
        }
     
        // Henter alle mødetidspunkter tilknyttet sælgeren
        List<TimeSlot> timeSlots = timeSlotRepository.GetAllTimeSlotsBySalesPerson(salesPersonId);
     
        // Undersøger, om sælgeren har reserverede eller bookede mødetidspunkter,
        // hvor sluttidspunktet endnu ikke er overskredet
        bool hasActiveTimeSlots = timeSlots.Any(t =>
            (t.TimeSlotStatus == "Reserved" || t.TimeSlotStatus == "Booked") &&
            t.EndTime > DateTime.UtcNow);
     
        // Forhindrer sletning, hvis sælgeren stadig har aktive møder
        if (hasActiveTimeSlots)
        {
            return Conflict();
        }
     
        // Frigiver sælgerens postnummerområder ved at sætte SalesPerson_Id til null
        postalCodeRepository.RemovePostalCodesBySalesPerson(salesPersonId);
     
        // Sletter alle sælgerens mødeforespørgsler
        meetingRequestRepository.DeleteMeetingRequestsBySalesPerson(salesPersonId);
     
        // Sletter alle sælgerens mødetidspunkter
        timeSlotRepository.DeleteTimeSlotsBySalesPerson(salesPersonId);
     
        // Sletter sælgeren gennem repositoriet
        bool deleted = salesPersonRepository.DeleteSalesPerson(salesPersonId);
     
        // Kontrollerer, om sletningen lykkedes
        if (!deleted)
        {
            return Conflict();
        }
     
        // Returnerer 200 OK, da sælgeren og de tilknyttede mødedata er slettet
        return Ok();
    }


    
    /*Henter alle postnummerområder*/
    //Bruges i AdminPage til at indlæse og opdatere oversigten over postnummerområder
    [HttpGet("postalcodeareas")]
    public ActionResult<List<PostalCodeArea>> GetAllPostalCodeAreas()
    {
        // Henter alle postnummerområder gennem repositoriet
        List<PostalCodeArea> postalCodeAreas = postalCodeRepository.GetAllPostalCodeAreas();

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(postalCodeAreas);
    }


    
    /* Opretter et nyt postnummerområde*/
    // Bruges i PostalCodeAreaWindow, når administratoren opretter et nyt postnummerområde.
    [HttpPost("postalcodeareas")]
    public ActionResult<PostalCodeArea> CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        // Kontrollerer, om alle påkrævede oplysninger er udfyldt.
        if (string.IsNullOrWhiteSpace(postalCodeArea.PostalCode) || string.IsNullOrWhiteSpace(postalCodeArea.CityName))
        {
            return BadRequest();
        }

        // Kontrollerer, at postnummeret består af fire cifre.
        if (postalCodeArea.PostalCode.Length != 4)
        {
            return BadRequest();
        }

        // Kontrollerer, om postnummeret allerede eksisterer.
        if (postalCodeRepository.GetByPostalCode(postalCodeArea.PostalCode) != null)
        {
            return Conflict();
        }

        // Sikrer, at postnummerområdet oprettes uden en tilknyttet sælger
        postalCodeArea.SalesPerson_Id = null;

        // Gemmer det nye postnummerområde gennem repositoriet.
        PostalCodeArea newPostalCodeArea = postalCodeRepository.CreatePostalCodeArea(postalCodeArea);

        // Returnerer 201 Created sammen med det oprettede postnummerområde.
        return StatusCode(201, newPostalCodeArea);
    }


    /* Tildeler et postnummerområde til en sælger */
    // Bruges i PostalCodeAreaWindow, når administratoren tildeler et postnummerområde til en sælger.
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
    // Bruges i PostalCodeAreaWindow, når administratoren fjerner et postnummerområde fra en sælger.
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
    // Bruges i PostalCodeAreaWindow, når administratoren sletter et postnummerområde.
    [HttpDelete("postalcodeareas/{postalCodeAreaId}")]
    public ActionResult DeletePostalCodeArea(string postalCodeAreaId)
    {
        // Henter postnummerområdet ud fra dets Id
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