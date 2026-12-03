using System.Net.Http.Json;

namespace Frontend.Logic;

public class LoginService
{
    private readonly HttpClient httpClient;
    private int? salesPersonId;

    // Dependency Injection gennem constructoren
    public LoginService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<bool> Login(string email, string password)
    {
        // Opretter en samling med loginoplysninger
        Dictionary<string, string> loginData = new Dictionary<string, string>();

        loginData.Add("email", email);
        loginData.Add("password", password);

        // Gør oplysningerne klar til HTTP-requesten
        FormUrlEncodedContent content = new FormUrlEncodedContent(loginData);

        // Sender oplysningerne til backend
        HttpResponseMessage response =
            await httpClient.PostAsync("Login/salesperson", content);

        if (!response.IsSuccessStatusCode)
        {
            salesPersonId = null;
            return false;
        }

        // Henter sælgerens ID fra HTTP-svaret
        salesPersonId = await response.Content.ReadFromJsonAsync<int>();

        return true;
    }

    public void Logout()
    {
        salesPersonId = null;
    }

    public bool IsLoggedIn()
    {
        if (salesPersonId == null)
        {
            return false;
        }

        return true;
    }

    public int? GetSalesPersonId()
    {
        return salesPersonId;
    }
}