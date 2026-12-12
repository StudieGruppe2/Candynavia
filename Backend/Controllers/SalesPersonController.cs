using Backend.Repositories; // gør det muligt at bruge repository interfaces i controlleren
using Core; //gør det muligt at anvende domæne klasser fra core
using Microsoft.AspNetCore.Mvc; // til api-controllere, routing og http-svar

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")] //definere den grundlæggende URL-sti - "controller" erstattes automatisk med klassens navn uden endelsen controller
public class SalesPersonController : ControllerBase
{
    //Controlleren afhænger af interfaces frem for konkrete repository-klasser dependency inversion
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IPostalCodeRepository postalCodeRepository;

    // Dependency Injection gennem constructoren.
    // Controlleren modtager de repository-implementeringer der er registreret i Program.cs.
    public SalesPersonController(ISalesPersonRepository salesPersonRepository, IPostalCodeRepository postalCodeRepository)
    {
        //Tildeler de modtagne referencer til klassens instansvariabler så Repositories kan anvendes i controllerens metoder
        this.salesPersonRepository = salesPersonRepository;
        this.postalCodeRepository = postalCodeRepository;
    }

    /*Finder den ansvarlige sælger ud fra den potentielle kundes postnummer
    Metoden kan returnere et SalesPerson-objekt eller et HTTP-statussvar*/
    //Definerer et HTTP GET-endpoint, hvor postnummeret modtages som route parameter
    [HttpGet("postalcode/{postalCode}")]
    public ActionResult<SalesPerson> GetByPostalCode(string postalCode)
    {
        //Kontrollerer at postnummeret består af fire tegn
        if (postalCode.Length != 4)
        {
            return BadRequest();
        }

        //Kalder GetByPostalCode i postalCodeRepository med postnummeret som argument for at finde det tilhørende postnummerområde
        PostalCodeArea? postalCodeArea = postalCodeRepository.GetByPostalCode(postalCode);
        
        // Kontrollerer,om postnummerområdet ikke findes eller om området ikke har en tilknyttet sælger
        // Returnerer HTTP 404 (Not Found), hvis en af betingelserne er opfyldt
        if (postalCodeArea == null || postalCodeArea.SalesPerson_Id == null)
        {
            return NotFound();
        }

        //Finder den ansvarlige sælger ved at anvende postnummerområdets SalesPerson_Id som argument i GetSalesPersonById.
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(postalCodeArea.SalesPerson_Id);

        //Kontrollerer om den tilknyttede sælger faktisk eksisterer, returnere HTTP 404 (Not Found) hvis sælgeren ikke findes
        if (salesPerson == null)
        {
            return NotFound();
        }

        //Opretter et nyt SalesPerson-objekt med de oplysninger som kundens frontend har brug for
        //Kodeordet sættes til en tom string af sikkerhedsmæssige årsager. Ved at oprette et nyt objekt undgår vi at ændre det oprindelige sælgerobjekt
        SalesPerson publicSalesPerson = new SalesPerson
        {
            SalesPerson_Id = salesPerson.SalesPerson_Id,
            Name = salesPerson.Name,
            Position = salesPerson.Position,
            Email = salesPerson.Email,
            Password = ""
        };

        //Returnerer HTTP-statuskoden 200 (OK) sammen med det nye sælgerobjekt
        return Ok(publicSalesPerson);
    }

    //TODO: bliver denne brugt noget sted? den har ingen http metode - det er kun selve repositorymetoden som bruges
    /*finder en sælger udfra id*/
    public ActionResult<SalesPerson> GetById(string salesPersonId)
    {
        //Henter sælgeren fra repositoriet ud fra sælgerens Id og returnerer resultatet direkte
        return salesPersonRepository.GetSalesPersonById(salesPersonId);
    }
}