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

// Vælger backendens adresse ud fra, hvor frontend kører
// Kører siden på localhost, bruges den lokale backend - ellers bruges backend på Azure
string backendUrl;

if (builder.HostEnvironment.BaseAddress.Contains("localhost"))
{
    backendUrl = "http://localhost:5002/";
}
else
{
    backendUrl = "https://apiserver2127-gwcdegdcbfedcybn.austriaeast-01.azurewebsites.net/";
}

// Registrerer HttpClient gennem Dependency Injection
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(backendUrl)
});

// Registrerer LoginService gennem Dependency Injection
builder.Services.AddScoped<LoginService>();

// Bygger og starter frontendapplikationen
await builder.Build().RunAsync();