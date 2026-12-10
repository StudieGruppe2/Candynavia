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
    private readonly IAdminRepository adminRepository;

    
    //Dependency injection gennem constructoren

    public LoginController(ISalesPersonRepository salesPersonRepository, IAdminRepository adminRepository)
    {
        this.salesPersonRepository = salesPersonRepository;
        this.adminRepository = adminRepository;
    }

    
    [HttpPost("salesperson")] //Definerer et endpoint der modtager HTTP POST-requests
    public ActionResult<int> Login([FromForm] string email, [FromForm] string password) //fromform fordi vi bruger FormUrlEncodedContent i serviceklassen
    {
        //tjekker om email og password er tomme eller kun indeholder whitespaces
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            //returnere 400 badrequest fordi infoen mangler
            return BadRequest("Email and password are required");
        }
        
        //Finder sælgeren ud fra email, ved at kalde GetByEmail metoden i SalesPersonRepository
        SalesPerson? salesPerson = salesPersonRepository.GetByEmail(email);

        //Kontrollerer om sælgeren ikke findes og om adgangskode ikke matcher den gemte adgangskode
        if (salesPerson == null || salesPerson.Password != password)
        {
            //returnere 401 unorthorized 
            return Unauthorized("Invalid email or password");
        }

        //Returnerer 200 ok med sælgerens id hvis login oplysningerne er korrekte
        return Ok(salesPerson.SalesPerson_Id);
    }

    [HttpPost("admin")] //Definerer et endpoint der modtager HTTP POST-requests til admin login
        public ActionResult<string> AdminLogin([FromForm] string email, [FromForm] string password) //fromform fordi vi bruger FormUrlEncodedContent i serviceklassen
        {
            //tjekker om email og password er tomme eller kun indeholder whitespaces
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                //returnere 400 badrequest fordi infoen mangler
                return BadRequest("Email and password are required");
            }

            //Finder admin ud fra email, ved at kalde GetByEmail metoden i AdminRepository
            Admin? admin = adminRepository.GetByEmail(email);

            //Kontrollerer om admin ikke findes og om adgangskode ikke matcher den gemte adgangskode
            if (admin == null || admin.Password != password)
            {
                //returnere 401 unauthorized
                return Unauthorized("Invalid email or password");
            }

            //Returnerer 200 ok med adminens id hvis login oplysningerne er korrekte
            return Ok(admin.Admin_Id);
        }
}