using Backend.Repositories; //Giver adgang til repository-interfaces
using Core; //Giver adgang til de fælles modelklasser
using Microsoft.AspNetCore.Mvc; //Giver adgang til controllerklasser, attributter og HTTP-resultater.

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")] //Anvender controllerens navn uden endelsen "controller" som route - så routen bliver "LoginRequest"

public class LoginController : ControllerBase //Klassen nedarver funktionalitet fra ControllerBase
{
    // Controlleren bruger interfacet i stedet for et bestemt repository
    //Det kaldes Dependency Inversion og gør det muligt at skifte mellem Memory og MongoDB

}