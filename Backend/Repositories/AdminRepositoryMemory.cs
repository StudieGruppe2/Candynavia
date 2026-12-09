using Core;

namespace Backend.Repositories;

public class AdminRepositoryMemory
{
    //Gemmer administraterne i hukommelsen i stedet for en database
    public readonly List<Admin> Admins;

    //Henter en admin udfra email
    public Admin? GetByEmail(string email)
    {
        return 
    }
}