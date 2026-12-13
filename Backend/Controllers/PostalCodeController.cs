using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class PostalCodeController : ControllerBase
{
    // Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser
    // Dette følger Dependency Inversion-princippet og gør det muligt at skifte mellem Memory- og MongoDB-implementeringer uden at ændre controlleren
    private readonly IPostalCodeRepository postalCodeRepository;


    // Dependency Injection gennem constructoren
    // Controlleren modtager de afhængigheder, der er registreret i Program.cs
    public PostalCodeController(IPostalCodeRepository postalCodeRepository)
    {
        //Gemmer de modtagne referencer i instansvariablerne, så de kan anvendes i controllerens metoder
        this.postalCodeRepository = postalCodeRepository;
    }


    /*Henter et specifikt postnummerområde*/
    [HttpGet("{postalCode}")]
    public ActionResult<PostalCodeArea> GetByPostalCode(string postalCode)
    {
        //Kontrollere at postnummeret består af fire tegn
        if (postalCode.Length != 4)  
        {
            return BadRequest();
        }

        //Henter postnummerområdet ud fra postnummeret gennem repositoriet
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetByPostalCode(postalCode);

        //Kontrollere om postnummerområdet eksisterer
        if (postalCodeArea == null)
        {
            return NotFound();
        }

        //Returnerer 200 OK sammen med det fundne postnummerområde
        return Ok(postalCodeArea);
    }


    /*Henter alle postnummerområder*/
    [HttpGet("all/postalcodes")]
    public ActionResult<List<PostalCodeArea>> GetAllPostalCodeAreas()
    {
        //Henter alle postnummerområder gennem repositoriet
        List<PostalCodeArea> postalCodeAreas = postalCodeRepository.GetAllPostalCodeAreas();

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(postalCodeAreas);
    }


    /*Henter alle postnummerområder tilknyttet en bestemt sælger*/
    //Bruges til at hente de postnummerområder, som en bestemt sælger er ansvarlig for
    [HttpGet("all/salesperson/postalcodes/{salesPersonId}")]
    public ActionResult<List<PostalCodeArea>> GetPostalCodeBySalesPerson(string salesPersonId)
    {
        // Henter sælgerens postnummerområder gennem repositoriet
        List<PostalCodeArea> postalCodeAreas = postalCodeRepository.GetPostalCodeBySalesPerson(salesPersonId);

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(postalCodeAreas);
    }
}