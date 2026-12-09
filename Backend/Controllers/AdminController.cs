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

    //Dependency Injection gennem constructoren
    public AdminController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository)
    {
        // Gemmer referencerne, så de kan bruges i controllerens metoder
        this.salesPersonRepository = salesPersonRepository;
	    this.postalCodeRepository = postalCodeRepository;

    }

    // henter alle sælgere
    [HttpGet("{salespersons}")]
    public ActionResult<List<PostalCodeArea>> GetAllSalesPerson()
    {
        throw new NotImplementedException();
    }

    // opretter en sælger
    [HttpPost("salespersons")]
    public ActionResult<SalesPerson> CreateSalesPerson(SalesPerson salesPerson)
    {
        throw new NotImplementedException();
    }

    // opdatere en sælger
    [HttpPut("salespersons/{salesPersonId}")]
    public ActionResult UpdateSalesPerson(int salesPersonId, SalesPerson salesPerson)
    {
        throw new NotImplementedException();
    }

    //sletter en sælger
    [HttpDelete("salespersons/{salesPersonId}")]
    public ActionResult DeleteSalesPerson (int salesPersonId)
    {
        throw new  NotImplementedException();
    }


    // Postnummerområder 


    // opretter et nyt område
    [HttpPost("postalcodeareas")]
    public ActionResult CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        throw new NotImplementedException();
    }

    // tildeler et område til en sælger
    [HttpPut("postalcodeareas/{postalCodeAreaId}/salesperson/{salesPersonId}")] 
    public ActionResult AssignPostalCodeArea(int postalCodeAreaId, int salesPersonId)
    {
        throw new NotImplementedException();
    }

    //fjerner sælgeren fra et område
    [HttpDelete("postalcodeareas/{postalCodeAreaId}/salesperson")] 
    public ActionResult RemovePostalCodeAreaFromSalesPerson(int postalCodeAreaId)
    {
        throw new NotImplementedException();
    }

    // sletter et område
    [HttpDelete("postalcodeareas/{postalCodeAreaId}")]     
    public ActionResult RemovePostalCodeArea(int postalCodeAreaId)
    {
        throw new NotImplementedException();
    }
}
