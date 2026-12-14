namespace Frontend.Logic;
 
// Håndterer login, logout og brugerens lokale loginstatus.
// Adskiller loginlogikken fra frontendkomponenternes øvrige funktionalitet.
public class LoginService
{
    // Instansvariabler
    private readonly HttpClient httpClient; // Kommunikation med backend
    private string? salesPersonId; // Id på den indloggede sælger
    private string? adminId; // Id på den indloggede administrator
 
 
    // Dependency Injection gennem constructoren
    public LoginService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }
 
 
    /* Håndterer login for en sælger */
    public async Task<bool> SalesPersonLogin(string email, string password)
    {
        // Sender loginoplysningerne og gemmer sælgerens Id
        salesPersonId = await SendLoginRequest("Login/salesperson", email, password);
 
        // Returnerer true, hvis sælgerens Id blev modtaget
        return salesPersonId != null;
    }
 
 
    /* Håndterer login for en administrator */
    public async Task<bool> AdminLogin(string email, string password)
    {
        // Sender loginoplysningerne og gemmer administratorens Id
        adminId = await SendLoginRequest("Login/admin", email, password);
 
        // Returnerer true, hvis administratorens Id blev modtaget
        return adminId != null;
    }
 
 
    /* Logger brugeren ud ved at nulstille de gemte Id'er */
    public void Logout()
    {
        salesPersonId = null;
        adminId = null;
    }
 
 
    /* Kontrollerer sælgerens lokale loginstatus */
    public bool IsSalesPersonLoggedIn()
    {
        // Returnerer true, hvis der er gemt et sælger-Id
        return salesPersonId != null;
    }
 
 
    /* Kontrollerer administratorens lokale loginstatus */
    public bool IsAdminLoggedIn()
    {
        // Returnerer true, hvis der er gemt et administrator-Id
        return adminId != null;
    }
 
 
    /* Returnerer det gemte sælger-Id */
    public string? GetSalesPersonId()
    {
        return salesPersonId;
    }
 
 
    /* Fælles hjælpemetode til sælger- og administratorlogin */
    private async Task<string?> SendLoginRequest(string endpoint, string email, string password)
    {
        // Nulstiller en eventuel tidligere brugers loginstatus
        Logout();
 
        // Normaliserer e-mailen, så den matcher formatet i databasen
        email = email.Trim().ToLower();
 
        // Opretter URL med loginoplysninger som query-parametre
        string url = $"{endpoint}?email={email}&password={password}";
 
        // Sender en POST-request uden request body og afventer svaret
        HttpResponseMessage response = await httpClient.PostAsync(url, null);
 
        // Returnerer null, hvis login mislykkedes
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }
 
        // Returnerer brugerens Id fra HTTP-svaret
        return await response.Content.ReadAsStringAsync();
    }
}