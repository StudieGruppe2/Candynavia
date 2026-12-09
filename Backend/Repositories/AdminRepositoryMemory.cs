using Core;

namespace Backend.Repositories;

public class AdminRepositoryMemory
{
    //Gemmer administraterne i hukommelsen i stedet for en database
    public readonly List<Admin> admins;

    //Henter en admin udfra email
    public Admin? GetByEmail(string email)
    {
        //finder den første admin med samme email
        return admins.FirstOrDefault(a => a.Email == email);
 
    }

    /*finder en admin ud fra id*/
    public Admin? GetById(string adminId)
    {
        //finder denførste admin udfra id
        return admins.FirstOrDefault(s => s.Admin_Id == adminId);
    }

}