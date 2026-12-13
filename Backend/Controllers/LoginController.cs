using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    // Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser
    // Dette følger Dependency Inversion-princippet og gør det muligt at skifte mellem Memory- og MongoDB-implementeringer uden at ændre controlleren
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly IAdminRepository adminRepository;


    // Dependency Injection gennem constructoren
    // Controlleren modtager de afhængigheder, der er registreret i Program.cs
    public LoginController(ISalesPersonRepository salesPersonRepository, IAdminRepository adminRepository)
    {
        // Gemmer de modtagne referencer i instansvariablerne så de kan anvendes i controllerens metoder.
        this.salesPersonRepository = salesPersonRepository;
        this.adminRepository = adminRepository;
    }


    /* Håndterer login for en sælger */
    // Definerer et HTTP POST-endpoint til sælgerlogin
    // FromForm anvendes, fordi LoginService sender oplysningerne med FormUrlEncodedContent
    [HttpPost("salesperson")]
    public ActionResult<string> SalesPersonLogin([FromForm] string email, [FromForm] string password)
    {
        // Kontrollerer, om e-mail eller adgangskode er tom eller kun indeholder mellemrum
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            // Returnerer 400 Bad Request, hvis loginoplysningerne mangler
            return BadRequest();
        }

        // Henter sælgeren ud fra e-mail gennem repositoriet
        SalesPerson? salesPerson = salesPersonRepository.GetByEmail(email);

        // Kontrollerer, om sælgeren ikke eksisterer, eller om adgangskoden ikke matcher
        if (salesPerson == null || salesPerson.Password != password)
        {
            // Returnerer 401 Unauthorized, hvis loginoplysningerne er ugyldige
            return Unauthorized();
        }

        // Returnerer 200 OK sammen med sælgerens Id
        return Ok(salesPerson.SalesPerson_Id);
    }


    /* Håndterer login for en administrator */
    // Definerer et HTTP POST-endpoint til administratorlogin
    // FromForm anvendes, fordi LoginService sender oplysningerne med FormUrlEncodedContent
    [HttpPost("admin")]
    public ActionResult<string> AdminLogin([FromForm] string email, [FromForm] string password)
    {
        // Kontrollerer, om e-mail eller adgangskode er tom eller kun indeholder mellemrum
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            // Returnerer 400 Bad Request, hvis loginoplysningerne mangler
            return BadRequest();
        }

        // Henter administratoren ud fra e-mail gennem repositoriet
        Admin? admin = adminRepository.GetByEmail(email);

        // Kontrollerer, om administratoren ikke eksisterer, eller om adgangskoden ikke matcher
        if (admin == null || admin.Password != password)
        {
            // Returnerer 401 Unauthorized, hvis loginoplysningerne er ugyldige
            return Unauthorized();
        }

        // Returnerer 200 OK sammen med administratorens Id
        return Ok(admin.Admin_Id);
    }
}