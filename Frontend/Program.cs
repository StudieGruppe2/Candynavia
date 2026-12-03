using Frontend;
using Frontend.Logic;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

//bruges til at lave vores kalender på calendar page
builder.Services.AddRadzenComponents();

// Tilknytter hovedkomponenten App til index.html
builder.RootComponents.Add<App>("#app");

// Gør det muligt at ændre eksempelvis sidens titel
builder.RootComponents.Add<HeadOutlet>("head::after");

// Henter backendens adresse fra wwwroot/appsettings.json
var backendUrl = builder.Configuration["BackendUrl"] 
                 ?? "http://localhost:5002/";

// Registrerer HttpClient gennem Dependency Injection
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(backendUrl)
});

// Registrerer LoginService gennem Dependency Injection
builder.Services.AddScoped<LoginService>();

// Bygger og starter frontendapplikationen
await builder.Build().RunAsync();