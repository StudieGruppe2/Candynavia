namespace Frontend.Logic;

public class LoginService
{
    HttpClient httpClient;
    private int? salesPersonId;
    private bool isLoggedIn;

    public Task<bool> Login(string email, string password)
    {
        
        return false;
        
        return true;
    }

    public void Logout()
    {
        salesPersonId = 0;
        isLoggedIn = false;
    }

    public bool IsLoggedIn()
    {
        return 
    }

    public int? GetSalesPersonId()
    {
        return 
    }

}