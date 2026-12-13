namespace Frontend.Logic;

public class LoginService
{
    // HttpClient til kommunikation med backend
    private readonly HttpClient http;

    // Gemmer den indloggede brugers Id - kun det ene af dem har en værdi ad gangen
    private string? salesPersonId;
    private string? adminId;


    // Dependency Injection af HttpClient gennem constructoren
    public LoginService(HttpClient http)
    {
        this.http = http;
    }


    /* Logger brugeren ind og returnerer brugerens rolle - eller en tom tekst hvis login mislykkes */
    public async Task<string> Login(string email, string password)
    {
        // Logger en eventuel tidligere bruger ud
        Logout();

        // Lægger loginoplysningerne i en Dictionary: feltnavn → værdi
        Dictionary<string, string> loginData = new Dictionary<string, string>();
        loginData.Add("email", email);
        loginData.Add("password", password);

        // Sender loginoplysningerne til backend som formulardata
        HttpResponseMessage response = await http.PostAsync("Login", new FormUrlEncodedContent(loginData));

        // Kontrollerer, om login mislykkedes
        if (!response.IsSuccessStatusCode)
        {
            return "";
        }

        // Læser svaret fra backend, fx "SalesPerson:65a1..." eller "Admin:65b2..."
        string result = await response.Content.ReadAsStringAsync();

        // Deler svaret ved : så rollen og Id'et adskilles
        string[] parts = result.Split(':');
        string role = parts[0];
        string id = parts[1];

        // Gemmer Id'et ud fra brugerens rolle
        if (role == "SalesPerson")
        {
            salesPersonId = id;
        }
        else if (role == "Admin")
        {
            adminId = id;
        }

        // Returnerer rollen, så LoginPage ved hvor brugeren skal sendes hen
        return role;
    }


    /* Logger brugeren ud ved at nulstille begge Id'er */
    public void Logout()
    {
        salesPersonId = null;
        adminId = null;
    }


    /* Kontrollerer, om en bruger med den angivne rolle er logget ind */
    public bool IsLoggedIn(string role)
    {
        if (role == "SalesPerson")
        {
            return salesPersonId != null;
        }

        if (role == "Admin")
        {
            return adminId != null;
        }

        return false;
    }


    /* Returnerer den indloggede sælgers Id */
    public string? GetSalesPersonId()
    {
        return salesPersonId;
    }


    /* Returnerer den indloggede administrators Id */
    public string? GetAdminId()
    {
        return adminId;
    }
}