using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class SalesPersonController : ControllerBase
{
    //Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser
    //Dette følger Dependency Inversion-princippet og gør det muligt at skifte mellem Memory- og MongoDB-implementeringer uden at ændre controlleren
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IPostalCodeRepository postalCodeRepository;


    //Dependency Injection gennem constructoren
    //Controlleren modtager de afhængigheder, der er registreret i Program.cs
    public SalesPersonController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository)
    {
        //gemmer de modtagne referencer i instansvariablerne, så de kan anvendes i controllerens metoder.
        this.salesPersonRepository = salesPersonRepository;
        this.postalCodeRepository = postalCodeRepository;
    }


    /*Finder den ansvarlige sælger ud fra kundens postnummer*/
    //Bruges i Contact.razor, når kunden søger efter den ansvarlige sælger i sit postnummerområde
    [HttpGet("postalcode/{postalCode}")]
    public ActionResult<SalesPerson> GetByPostalCode(string postalCode)
    {
        // Kontrollerer at postnummeret består af fire cifre
        if (postalCode.Length != 4)
        {
            return BadRequest();
        }

        // Henter postnummerområdet ud fra postnummeret gennem repositoriet
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetByPostalCode(postalCode);

        // Kontrollerer, om postnummerområdet eksisterer og har en tilknyttet sælger
        if (postalCodeArea == null || postalCodeArea.SalesPerson_Id == null)
        {
            return NotFound();
        }

        // Henter den ansvarlige sælger ud fra postnummerområdets SalesPerson_Id
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(postalCodeArea.SalesPerson_Id);

        // Kontrollerer, om sælgeren eksisterer
        if (salesPerson == null)
        {
            return NotFound();
        }

        // Opretter et nyt SalesPerson-objekt med de oplysninger, kunden har brug for
        // Sælgerobjektet fra databasen returneres ikke direkte, da det indeholder
        // adgangskode og telefonnummer, som kunden ikke må se.
        // Kun de felter, som Contact og RequestWindow bruger, kopieres over
        SalesPerson publicSalesPerson = new SalesPerson
        {
            SalesPerson_Id = salesPerson.SalesPerson_Id,
            Name = salesPerson.Name,
            Position = salesPerson.Position,
            Email = salesPerson.Email,
            Password = ""
        };

        // Returnerer 200 OK sammen med det nye sælgerobjekt.
        return Ok(publicSalesPerson);
    }
}