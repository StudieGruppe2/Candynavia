using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class AdminController : ControllerBase
{
    //Controlleren bruger interfacet i stedet for et bestemt repository
    //Det kaldes Dependency Inversion og gør det muligt at skifte mellem Memory og MongoDB
    private readonly IPostalCodeRepository postalCodeRepository;
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IAdminRepository adminRepository;

    //Dependency Injection gennem constructoren
    public AdminController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository, IAdminRepository adminRepository)
    {
        // Gemmer referencerne, så de kan bruges i controllerens metoder
        this.salesPersonRepository = salesPersonRepository;
        this.postalCodeRepository = postalCodeRepository;
        this.adminRepository = adminRepository;
    }



    /*henter alle sælgere*/
    [HttpGet("salespersons")]
    public ActionResult<List<SalesPerson>> GetAllSalesPerson()
    {
        List<SalesPerson> salesPersons = salesPersonRepository.GetAllSalesPersons();

        return salesPersons;
    }



   /*Opretter en sælger og tildeler ledige postnumre i den valgte landsdel*/
    [HttpPost("salespersons")]
    public ActionResult<SalesPerson> CreateSalesPerson(SalesPerson salesPerson, string selectedRegion) 
    {
    //Kontrollerer om de påkrævede felter er udfyldt
    if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
        string.IsNullOrWhiteSpace(salesPerson.Email) ||
        string.IsNullOrWhiteSpace(salesPerson.Phone) ||
        string.IsNullOrWhiteSpace(salesPerson.Position) ||
        string.IsNullOrWhiteSpace(salesPerson.Password))
    {
        return BadRequest("You must enter name, email, phone, position and password");
    }

    //Validerer formatet på sælgerens email
    if (!salesPerson.Email.Contains("@") || !salesPerson.Email.Contains("."))
    {
        return BadRequest("Invalid email");
    }

    //Kontrollerer om der allerede findes en sælger eller admin med samme email
    if (salesPersonRepository.GetByEmail(salesPerson.Email) != null || adminRepository.GetByEmail(salesPerson.Email) != null)
    {
        return Conflict("Email already exists");
    }

    //Kontrollerer om der er valgt en landsdel
    if (string.IsNullOrWhiteSpace(selectedRegion))
    {
        return BadRequest("You must select a region");
    }

    //Finder alle ledige postnummerområder i den valgte landsdel
    List<PostalCodeArea> selectedAreas = postalCodeRepository.GetAllPostalCodeAreas().Where(area => area.GetRegion() == selectedRegion && area.SalesPerson_Id == null).ToList();

    //Kontrollerer om der er ledige postnumre i landsdelen
    if (selectedAreas.Count == 0)
    {
        return Conflict("There are no available postal codes in the selected region");
    }

    //Gemmer den nye sælger i repositoryet
    SalesPerson newSalesPerson = salesPersonRepository.CreateSalesPerson(salesPerson);

    //Tildeler de ledige postnummerområder til den nye sælger
    foreach (PostalCodeArea area in selectedAreas)
    {
        bool updated = postalCodeRepository.SetSalesPersonsPostalCodeArea(area.PostalCodeArea_Id!, newSalesPerson.SalesPerson_Id!);

        //Kontrollerer om tildelingen lykkedes
        if (!updated)
        {
            return StatusCode(500, "Salesperson created, but postal code assignment failed");
        }
    }

    //Returnerer den oprettede sælger
    return Ok(newSalesPerson);
}



    /* Opdaterer en sælger - postnummerområdet er valgfrit, da det også kan tildeles gennem AssignPostalCodeArea */
    [HttpPut("salespersons/{salesPersonId}")]
    public ActionResult UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson, string? postalCodeAreaId = null)
    {
        // Henter den eksisterende sælger
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        if (existingSalesPerson == null)
        {
            return NotFound("Salesperson does not exist");
        }

        // Kontrollerer de påkrævede felter
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password))
        {
            return BadRequest("All required fields must be provided");
        }

        // Validerer emailformatet
        if (!salesPerson.Email.Contains("@") ||
            !salesPerson.Email.Contains("."))
        {
            return BadRequest("Invalid email");
        }

        // Kontrollerer, om email tilhører en anden sælger eller en admin
        SalesPerson? existingEmail = salesPersonRepository.GetByEmail(salesPerson.Email);

        if ((existingEmail != null && existingEmail.SalesPerson_Id != salesPersonId) || adminRepository.GetByEmail(salesPerson.Email) != null)
        {
            return Conflict("Email already exists");
        }

        // Opdaterer sælgerens oplysninger
        bool updated = salesPersonRepository.UpdateSalesPerson(salesPersonId, salesPerson);

        if (!updated)
        {
            return Conflict("Salesperson could not be updated");
        }

        // Tildeler kun et postnummerområde, hvis der er sendt et med
        if (!string.IsNullOrEmpty(postalCodeAreaId))
        {
            // Henter postnummerområdet ud fra ID
            PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

            if (postalCodeArea == null)
            {
                return NotFound("Postal code area does not exist");
            }

            // Kontrollerer, om området tilhører en anden sælger
            if (postalCodeArea.SalesPerson_Id != null && postalCodeArea.SalesPerson_Id != salesPersonId)
            {
                return Conflict("Postal code area is assigned to another salesperson");
            }

            // Tildeler området, hvis sælgeren ikke allerede har det
            if (postalCodeArea.SalesPerson_Id != salesPersonId)
            {
                bool postalCodeUpdated = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, salesPersonId);

                if (!postalCodeUpdated)
                {
                    return StatusCode(500, "Salesperson updated, but postal code update failed");
                }
            }
        }

        return Ok("Salesperson updated successfully");
    }



    /*sletter en sælger*/
    [HttpDelete("salespersons/{salesPersonId}")]
    public ActionResult DeleteSalesPerson(string salesPersonId)
    {
        //henter sælgeren ud fra salesperson id
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        //Kontrollerer, om sælgeren eksisterer
        if (existingSalesPerson == null)
        {
            return NotFound("Salesperson does not exist");
        }


        // Frigiver alle sælgerens postnumre, så de ikke peger på en slettet sælger
        List<PostalCodeArea> salesPersonAreas = postalCodeRepository.GetPostalCodeBySalesPerson(salesPersonId);
    
        //Frigiver alle sælgerens postnumre
        foreach (PostalCodeArea area in salesPersonAreas)
        {
            bool removed = postalCodeRepository.SetSalesPersonsPostalCodeArea(area.PostalCodeArea_Id!, null);

            //Kontrollerer om postnummeret blev frigivet
            if (!removed)
            {
                return Conflict("Postal code area could not be released");
            }
        }
        
        //Sletter sælgeren gennem repositoryet
        bool deleted = salesPersonRepository.DeleteSalesPerson(salesPersonId);

        //Kontrollerer, om sletningen lykkedes
        if (!deleted)
        {
            return Conflict("Salesperson could not be deleted");
        }

        //Returnerer 200 OK hvis sælgeren er slettet
        return Ok("Salesperson deleted successfully");
    }



    /*henter alle postnummerområder*/
    [HttpGet("postalcodeareas")]
    public ActionResult<List<PostalCodeArea>> GetAllPostalCodeAreas()
    {
        List<PostalCodeArea> postalCodeAreas = postalCodeRepository.GetAllPostalCodeAreas();

        return postalCodeAreas;
    }



    /* Opretter et nyt postnummerområde */
    [HttpPost("postalcodeareas")]
    public ActionResult CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        //Kontrollerer om de påkrævede felter er udfyldt
        if (string.IsNullOrWhiteSpace(postalCodeArea.PostalCode) ||
            string.IsNullOrWhiteSpace(postalCodeArea.CityName))
        {
            return BadRequest("Postal code and city name are required");
        }

        //Kontrollerer at postnummeret består af fire cifre
        if (postalCodeArea.PostalCode.Length != 4)
        {
            return BadRequest("Invalid postal code");
        }

        // Kontrollerer, om postnummeret allerede eksisterer
        if (postalCodeRepository.GetByPostalCode(postalCodeArea.PostalCode) != null)
        {
            return Conflict("Postal code already exists");
        }

        //Gemmer det nye postnummerområde i repositoryet
        PostalCodeArea newPostalCodeArea = postalCodeRepository.CreatePostalCodeArea(postalCodeArea);

        //Returnerer det oprettede postnummerområde
        return Ok(newPostalCodeArea);
    }



    /*Tildeler et område til en sælger*/
    [HttpPut("postalcodeareas/{postalCodeAreaId}/salesperson/{salesPersonId}")]
    public ActionResult AssignPostalCodeArea(string postalCodeAreaId, string salesPersonId)
    {
        //Henter postnummerområdet og sælgeren
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);

        //Kontrollerer om begge objekter eksisterer
        if (postalCodeArea == null || salesPerson == null)
        {
            return NotFound("Postal code area or salesperson does not exist");
        }

        //Kontrollerer om sælgeren allerede har området
        if (postalCodeArea.SalesPerson_Id == salesPersonId)
        {
            return Ok("Postal code area is already assigned to this salesperson");
        }

        //Kontrollerer om en anden sælger har området
        if (postalCodeArea.SalesPerson_Id != null)
        {
            return Conflict("Postal code area is assigned to another salesperson");
        }

        //Tildeler området til sælgeren
        bool assigned = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, salesPersonId);

        if (!assigned)
        {
            return Conflict("Postal code area could not be assigned");
        }

        return Ok("Postal code area assigned successfully");
    }



    /*fjerner sælgeren fra et område*/
    [HttpDelete("postalcodeareas/{postalCodeAreaId}/salesperson")]
    public ActionResult RemovePostalCodeAreaFromSalesPerson(string postalCodeAreaId)
    {
        //Henter postnummerområdet
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

        //Kontrollerer om området eksisterer
        if (postalCodeArea == null)
        {
            return NotFound("Postal code area does not exist");
        }

        //Kontrollerer om området allerede er uden en sælger
        if (postalCodeArea.SalesPerson_Id == null)
        {
            return Ok("Postal code area has no assigned salesperson");
        }

        //Fjerner sælgerens reference fra området
        bool removed = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCodeAreaId, null);

        if (!removed)
        {
            return Conflict("Postal code area could not be removed from salesperson");
        }

        return Ok("Postal code area removed from salesperson successfully");
    }

    //

  
    
    /*Sletter et område*/
    [HttpDelete("postalcodeareas/{postalCodeAreaId}")]
    public ActionResult RemovePostalCodeArea(string postalCodeAreaId)
    {
        //Henter postnummerområdet
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetById(postalCodeAreaId);

        //Kontrollerer om området eksisterer
        if (postalCodeArea == null)
        {
            return NotFound("Postal code area does not exist");
        }

        //Kontrollerer om området er tildelt en sælger
        if (postalCodeArea.SalesPerson_Id != null)
        {
            return Conflict("Postal code area is assigned to a salesperson");
        }

        //Sletter området gennem repositoryet
        bool deleted = postalCodeRepository.DeletePostalCodeArea(postalCodeAreaId);

        if (!deleted)
        {
            return Conflict("Postal code area could not be deleted");
        }

        return Ok("Postal code area deleted successfully");
    }
}