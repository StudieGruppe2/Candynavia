using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
{
    // Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser.
    // Dette følger Dependency Inversion-princippet og gør det muligt at skifte
    // mellem Memory- og MongoDB-implementeringer uden at ændre controlleren.
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IPostalCodeRepository postalCodeRepository;
    private readonly IAdminRepository adminRepository;


    // Dependency Injection gennem constructoren.
    // Controlleren modtager de afhængigheder, der er registreret i Program.cs.
    public AdminController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository, IAdminRepository adminRepository)
    {
        // Gemmer de modtagne referencer i instansvariablerne,
        // så de kan anvendes i controllerens metoder.
        this.salesPersonRepository = salesPersonRepository;
        this.postalCodeRepository = postalCodeRepository;
        this.adminRepository = adminRepository;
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
            return BadRequest("You must enter name, email, phone, position and password");
        }

        // Kontrollerer, om sælgerens e-mail indeholder @ og punktum.
        if (!salesPerson.Email.Contains("@") || !salesPerson.Email.Contains("."))
        {
            return BadRequest("Invalid email");
        }

        // Kontrollerer, om e-mailen allerede anvendes af en sælger eller administrator.
        if (salesPersonRepository.GetByEmail(salesPerson.Email) != null || adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            // Returnerer 409 Conflict, hvis e-mailen allerede eksisterer.
            return Conflict("Email already exists");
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
            return NotFound("Salesperson does not exist");
        }

        // Kontrollerer, om alle påkrævede oplysninger er udfyldt
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password))
        {
            return BadRequest("All required fields must be provided");
        }

        // Kontrollerer, om sælgerens e-mail indeholder @ og punktum.
        if (!salesPerson.Email.Contains("@") || !salesPerson.Email.Contains("."))
        {
            return BadRequest("Invalid email");
        }

        // Undersøger, om e-mailen allerede anvendes af en sælger.
        SalesPerson? existingEmail = salesPersonRepository.GetByEmail(salesPerson.Email);

        // Kontrollerer, om e-mailen tilhører en anden sælger eller en administrator.
        if ((existingEmail != null && existingEmail.SalesPerson_Id != salesPersonId) || adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            return Conflict("Email already exists");
        }

        // Opdaterer sælgerens oplysninger gennem repositoriet.
        bool updated = salesPersonRepository.UpdateSalesPerson(salesPersonId, salesPerson);

        // Kontrollerer, om opdateringen lykkedes.
        if (!updated)
        {
            return Conflict("Salesperson could not be updated");
        }

        // Tildeler kun et postnummerområde, hvis der er modtaget et ID.
        if (!string.IsNullOrEmpty(postalCodeAreaId))
        {
            // Henter postnummerområdet ud fra dets ID.
            PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

            // Kontrollerer, om postnummerområdet eksisterer.
            if (postalCodeArea == null)
            {
                return NotFound("Postal code area does not exist");
            }

            // Kontrollerer, om postnummerområdet allerede tilhører en anden sælger.
            if (postalCodeArea.SalesPerson_Id != null && postalCodeArea.SalesPerson_Id != salesPersonId)
            {
                return Conflict("Postal code area is assigned to another salesperson");
            }

            // Tildeler postnummerområdet, hvis sælgeren ikke allerede har det.
            if (postalCodeArea.SalesPerson_Id != salesPersonId)
            {
                bool postalCodeUpdated = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, salesPersonId);

                // Kontrollerer, om tildelingen af postnummerområdet lykkedes.
                if (!postalCodeUpdated)
                {
                    return StatusCode(500, "Salesperson updated, but postal code update failed");
                }
            }
        }

        // Returnerer 200 OK, da sælgerens oplysninger er opdateret.
        return Ok("Salesperson updated successfully");
    }

    

    /* Sletter en sælger */
    [HttpDelete("salespersons/{salesPersonId}")]
    public ActionResult DeleteSalesPerson(string salesPersonId)
    {
        // Henter den eksisterende sælger ud fra sælgerens ID.
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        // Kontrollerer, om sælgeren eksisterer.
        if (existingSalesPerson == null)
        {
            return NotFound("Salesperson does not exist");
        }

        // Henter alle postnummerområder, der er tilknyttet sælgeren.
        List<PostalCodeArea> salesPersonAreas = postalCodeRepository.GetPostalCodeBySalesPerson(salesPersonId);

        // Gennemgår og frigiver sælgerens postnummerområder,
        // så de ikke længere refererer til den sælger, der skal slettes.
        foreach (PostalCodeArea area in salesPersonAreas)
        {
            bool removed = postalCodeRepository.SetSalesPersonsPostalCodeArea(area.PostalCodeArea_Id!, null);

            // Kontrollerer, om postnummerområdet blev frigivet.
            if (!removed)
            {
                return Conflict("Postal code area could not be released");
            }
        }

        // Sletter sælgeren gennem repositoriet.
        bool deleted = salesPersonRepository.DeleteSalesPerson(salesPersonId);

        // Kontrollerer, om sletningen lykkedes.
        if (!deleted)
        {
            return Conflict("Salesperson could not be deleted");
        }

        // Returnerer 200 OK, da sælgeren er slettet.
        return Ok("Salesperson deleted successfully");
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
            return BadRequest("Postal code and city name are required");
        }

        // Kontrollerer, at postnummeret består af fire cifre.
        if (postalCodeArea.PostalCode.Length != 4 ||
            !postalCodeArea.PostalCode.All(c => c >= '0' && c <= '9'))
        {
            return BadRequest("Invalid postal code");
        }

        // Kontrollerer, om postnummeret allerede eksisterer.
        if (postalCodeRepository.GetByPostalCode(postalCodeArea.PostalCode) != null)
        {
            return Conflict("Postal code already exists");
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
            return NotFound("Postal code area or salesperson does not exist");
        }

        // Kontrollerer, om postnummerområdet allerede er tildelt sælgeren.
        if (postalCodeArea.SalesPerson_Id == salesPersonId)
        {
            return Ok("Postal code area is already assigned to this salesperson");
        }

        // Kontrollerer, om postnummerområdet allerede tilhører en anden sælger.
        if (postalCodeArea.SalesPerson_Id != null)
        {
            return Conflict("Postal code area is assigned to another salesperson");
        }

        // Tildeler postnummerområdet til sælgeren gennem repositoriet.
        bool assigned = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, salesPersonId);

        // Kontrollerer, om tildelingen lykkedes.
        if (!assigned)
        {
            return Conflict("Postal code area could not be assigned");
        }

        // Returnerer 200 OK, da postnummerområdet er tildelt sælgeren.
        return Ok("Postal code area assigned successfully");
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
            return NotFound("Postal code area does not exist");
        }

        // Kontrollerer, om postnummerområdet allerede er uden en tilknyttet sælger.
        if (postalCodeArea.SalesPerson_Id == null)
        {
            return Ok("Postal code area has no assigned salesperson");
        }

        // Fjerner referencen til sælgeren ved at sætte SalesPerson_Id til null.
        bool removed = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, null);

        // Kontrollerer, om tilknytningen blev fjernet.
        if (!removed)
        {
            return Conflict("Postal code area could not be removed from salesperson");
        }

        // Returnerer 200 OK, da tilknytningen til sælgeren er fjernet.
        return Ok("Postal code area removed from salesperson successfully");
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
            return NotFound("Postal code area does not exist");
        }

        // Kontrollerer, om postnummerområdet er tilknyttet en sælger.
        if (postalCodeArea.SalesPerson_Id != null)
        {
            return Conflict("Postal code area is assigned to a salesperson");
        }

        // Sletter postnummerområdet gennem repositoriet.
        bool deleted = postalCodeRepository.DeletePostalCodeArea(postalCodeAreaId);

        // Kontrollerer, om sletningen lykkedes.
        if (!deleted)
        {
            return Conflict("Postal code area could not be deleted");
        }

        // Returnerer 200 OK, da postnummerområdet er slettet.
        return Ok("Postal code area deleted successfully");
    }
}