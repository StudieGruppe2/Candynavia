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
    [HttpGet("{salespersons}")]
    public ActionResult<List<SalesPerson>> GetAllSalesPerson()
    {
        List<SalesPerson> salesPersons = salesPersonRepository.GetAllSalesPersons();
       
        return salesPersons;
    }
    

    
    /*opretter en sælger*/
    [HttpPost("salespersons")]
    public ActionResult<SalesPerson> CreateSalesPerson(string admin_id, SalesPerson salesPerson)
    {
        //Finder administratoren ud fra Id - så vi sikre det er en admin der er igang med at oprette en ny sælger
        Admin? admin = adminRepository.GetById(admin_id);

        //Kontrollerer, om administratoren eksisterer
        if (admin == null)
        {
            return StatusCode(403, "Only administrators can create salespersons");
        }
        
        //tjekker om der er udfyldt info på de påkrævet felter -
        //postnummer må gerne være tomt, da en sælger kan oprettes inden de har fået salgsområde
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password))
        {
            return BadRequest("You must enter name, email, phone, position and password");
        }

        //Validerer formatet på sælgerens email
        if (!salesPerson.Email.Contains("@") //skal indeholde @
            || !salesPerson.Email.Contains(".")) //Skal indeholde .
        {
            return BadRequest(); //email er ikke korrekt skrevet
        }
        
        // Kontrollerer, om der allerede findes en sælger med samme email
        if (salesPersonRepository.GetByEmail(salesPerson.Email) != null)
        {
            return Conflict("Email already exists");
        }
        
        //Gemmer den nye sælger i repositoryet
        SalesPerson newSalesPerson = salesPersonRepository.CreateSalesPerson(salesPerson);

        //Returnerer den oprettede sælger
        return Ok(newSalesPerson);
    }

    
    
    /*opdatere en sælger*/
    [HttpPut("salespersons/{salesPersonId}")]
    public ActionResult UpdateSalesPerson(string admin_id, string salesPersonId, SalesPerson salesPerson, string postalCode)
    {
        //Finder administratoren ud fra Id - så vi sikre det er en admin der er igang med at oprette en ny sælger
        Admin? admin = adminRepository.GetById(admin_id);

        //Kontrollerer, om administratoren eksisterer
        if (admin == null)
        {
            return StatusCode(403, "Only administrators can create salespersons");
        }
        
        //henter den sælgeren der oprettes udfra salesperson id
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);
        
        //Kontrollerer, om sælgeren eksisterer
        if (existingSalesPerson == null)
        {
            return NotFound("Salesperson does not exist");
        }
        
        //tjekker om der er udfyldt info på de påkrævet felter -
        if (string.IsNullOrWhiteSpace(salesPerson.Name) ||
            string.IsNullOrWhiteSpace(salesPerson.Email) ||
            string.IsNullOrWhiteSpace(salesPerson.Phone) ||
            string.IsNullOrWhiteSpace(salesPerson.Position) ||
            string.IsNullOrWhiteSpace(salesPerson.Password) ||
            string.IsNullOrWhiteSpace(postalCode))
        {
            return BadRequest("You must enter name, email, phone, position, password and postal code");
        }
        
        //Validerer formatet på sælgerens email
        if (!salesPerson.Email.Contains("@") //skal indeholde @
            || !salesPerson.Email.Contains(".")) //Skal indeholde .
        {
            return BadRequest(); //email er ikke korrekt skrevet
        }
        
        // Kontrollerer, om der allerede findes en sælger med samme email
        if (salesPersonRepository.GetByEmail(salesPerson.Email) != null)
        {
            return Conflict("Email already exists");
        }

        //Henter det valgte postnummerområde
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetByPostalCode(postalCode);

        //Kontrollerer om postnummerområdet eksisterer
        if (postalCodeArea == null)
        {
            return NotFound("Postal code does not exist");
        }
        
        // Kontrollerer, om postnummeret tilhører en anden sælger
        if (postalCodeArea.SalesPerson_Id != null && postalCodeArea.SalesPerson_Id != salesPersonId)
        {
            return Conflict("Postal code is assigned to another salesperson");
        }
        
        // Opdaterer sælgerens oplysninger gennem repositoryet
        bool updated = salesPersonRepository.UpdateSalesPerson(salesPersonId, salesPerson);

        // Kontrollerer, om opdateringen lykkedes
        if (!updated)
        {
            return Conflict("Salesperson could not be updated");
        }
        
        // Tilknytter postnummerområdet til sælgeren
        bool postalCodeUpdated = postalCodeRepository.SetSalesPersonsPostalCodeArea(postalCode, salesPersonId);

        //Kontrollerer, om postnummerområdet blev opdateret
        if (!postalCodeUpdated)
        {
            return StatusCode(500,
                "Salesperson updated, but postal code update failed");
        }

        //Returnerer 200 OK, hvis begge opdateringer lykkedes
        return Ok("Salesperson updated successfully");
    }

    
    
    /*sletter en sælger*/
    [HttpDelete("salespersons/{salesPersonId}")]
    public ActionResult DeleteSalesPerson (string admin_id, string salesPersonId)
    {
        //Finder administratoren ud fra Id - så vi sikre det er en admin der er igang med at oprette en ny sælger
        Admin? admin = adminRepository.GetById(admin_id);

        //Kontrollerer, om administratoren eksisterer
        if (admin == null)
        {
            return StatusCode(403, "Only administrators can create salespersons");
        }
        
        //henter den sælgeren der oprettes udfra salesperson id
        SalesPerson? existingSalesPerson = salesPersonRepository.GetSalesPersonById(salesPersonId);
        
        //Kontrollerer, om sælgeren eksisterer
        if (existingSalesPerson == null)
        {
            return NotFound("Salesperson does not exist");
        }
        
        //Sletter sælgeren gennem repositoryet
        bool deleted = salesPersonRepository.DeleteSalesPerson(salesPersonId);

        //Kontrollerer, om sletningen lykkedes
        if (!deleted)
        {
            return Conflict("Salesperson could not be deleted");
        }

        //Returnerer 200 OK hvis sælgeren er slettet
        return Ok("Salesperson deleted successfully");    }
    
    

    /*opretter et nyt område*/
    [HttpPost("postalcodeareas")]
    public ActionResult CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        
    }
    
    
    

    /*tildeler et område til en sælger*/
    [HttpPut("postalcodeareas/{postalCodeAreaId}/salesperson/{salesPersonId}")] 
    public ActionResult AssignPostalCodeArea(string postalCodeAreaId, string salesPersonId)
    {
        throw new NotImplementedException();
    }
    
    
    

    /*fjerner sælgeren fra et område*/
    [HttpDelete("postalcodeareas/{postalCodeAreaId}/salesperson")] 
    public ActionResult RemovePostalCodeAreaFromSalesPerson(string postalCodeAreaId)
    {
        throw new NotImplementedException();
    }
    
    
    

    /*sletter et område*/
    [HttpDelete("postalcodeareas/{postalCodeAreaId}")]     
    public ActionResult RemovePostalCodeArea(string postalCodeAreaId)
    {
        throw new NotImplementedException();
    }
}
