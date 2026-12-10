using System.Net.Http.Json;

namespace Frontend.Logic;

public class LoginService
{
    //instans varialber
    private readonly HttpClient httpClient; //Privat readonly felt til kommunikation med backend
    private string? salesPersonId;// Privat nullable felt til opbevaring af den indloggede sælgers id - Er null når ingen sælger er logget ind
    private string? adminId;// Privat nullable felt til opbevaring af den indloggede admins id - Er null når ingen admin er logget ind

    // Dependency Injection gennem constructoren
    public LoginService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    /*asynkron metode som modtager sælgerens oplysninger og returnere en boolsk værdi*/
    public async Task<bool> SalesPersonLogin(string email, string password)
    {
        //TODO: Skal også ændres til query parameter
        //opretter en samling med loginoplysninger
        Dictionary<string, string> loginData = new Dictionary<string, string>();

        loginData.Add("email", email); //tilføjer email til samlingen
        loginData.Add("password", password); //tilføjer password til samlingen

        //Gør oplysningerne klar til HTTP-requesten
        FormUrlEncodedContent content = new FormUrlEncodedContent(loginData); //formaterer loginoplysningerne som URL-encoded form data

        //Sender oplysningerne til backend med post og afventer svaret
        HttpResponseMessage response = await httpClient.PostAsync("Login/salesperson", content); //sendes til Login-endpoin i login controller - og medsender vores content

        //tjekker om backenden har sendt en successtatuskode
        if (!response.IsSuccessStatusCode)
        {
            salesPersonId = null; //salespersonid sættes til null hvis der ikke er returneret en successtatuskode
            return false; //returnere false til frontend
        }

        //henter sælgerens Id fra HTTP-svaret og omdanner det til en string
        salesPersonId = await response.Content.ReadAsStringAsync();

        //returnerer true til LoginPage da login lykkedes
        return true;
    }

    /*asynkron metode som modtager adminens oplysninger og returnere en boolsk værdi*/
    public async Task<bool> AdminLogin(string email, string password)
    {
        //opretter en samling med loginoplysninger
        Dictionary<string, string> loginData = new Dictionary<string, string>();

        loginData.Add("email", email); //tilføjer email til samlingen
        loginData.Add("password", password); //tilføjer password til samlingen

        //Gør oplysningerne klar til HTTP-requesten
        FormUrlEncodedContent content = new FormUrlEncodedContent(loginData); //formaterer loginoplysningerne som URL-encoded form data

        //Sender oplysningerne til admin-endpointet i login controlleren og afventer svaret
        HttpResponseMessage response = await httpClient.PostAsync("Login/admin", content);

        //tjekker om backenden har sendt en successtatuskode
        if (!response.IsSuccessStatusCode)
        {
            adminId = null; //adminid sættes til null hvis der ikke er returneret en successtatuskode
            return false; //returnere false til frontend
        }

        //henter adminens Id fra HTTP-svaret
        adminId = await response.Content.ReadAsStringAsync();

        //returnerer true til LoginPage da login lykkedes
        return true;
    }

    /*Logger sælgeren eller admin ud ved at nulstille de gemte Id'er*/
    public void Logout()
    {
        salesPersonId = null;
        adminId = null;
    }

    /*kontrollerer sælgerens lokale loginstatus*/
    public bool IsLoggedIn() //TODO: tjekke om vi egentlig vil bruge den her - denbliver ikke brugt noget sted lige nu
    {
        //hvis der ikke er gemt et sælgerId, betragtes sælgeren som ikke logget ind
        if (salesPersonId == null)
        {
            return false;
        }

        return true;
    }

    /*kontrollerer adminens lokale loginstatus*/
    public bool IsAdminLoggedIn()
    {
        //hvis der ikke er gemt et adminId, betragtes admin som ikke logget ind
        if (adminId == null)
        {
            return false;
        }

        return true;
    }

    //returnerer det gemte sælgerid så andre frontendkomponenter kan anvende det
    public string? GetSalesPersonId()
    {
        return salesPersonId;
    }

    //returnerer det gemte adminid så andre frontendkomponenter kan anvende det
    public string? GetAdminId()
    {
        return adminId;
    }
}