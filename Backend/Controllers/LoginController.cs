using Backend.Repositories; //Giver adgang til repository-interfaces
using Core;
using Microsoft.AspNetCore.Identity.Data; //Giver adgang til de fælles modelklasser
using Microsoft.AspNetCore.Mvc; //Giver adgang til controllerklasser, attributter og HTTP-resultater.

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")] //Anvender controllerens navn uden endelsen "controller" som route - så routen bliver "LoginRequest"

public class LoginController : ControllerBase //Klassen nedarver funktionalitet fra ControllerBase
{
    // Controlleren bruger interfacet i stedet for et bestemt repository
    //Det kaldes Dependency Inversion og gør det muligt at skifte mellem Memory og MongoDB
    private readonly ISalesPersonRepository salesPersonRepository;
    
    //Dependency injection gennem constructoren

    public LoginController(ISalesPersonRepository salesPersonRepository)
    {
        this.salesPersonRepository = salesPersonRepository;
    }

    [HttpPost("salesperson")]
    public ActionResult<int> Login([FromForm] string email, [FromForm] string password) //fromform fordi vi bruger FormUrlEncodedContent i serviceklassen
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return BadRequest("Email and password are required");
        }
        
        // Finder sælgeren ud fra email
        SalesPerson? user = salesPersonRepository.GetByEmail(email);

        // Kontrollerer email og adgangskode
        if (user == null || user.Password != password)
        {
            return Unauthorized("Invalid email or password");
        }

        // Returnerer sælgerens ID
        return Ok(user.SalesPerson_Id);
    }
}