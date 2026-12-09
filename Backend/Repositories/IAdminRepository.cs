using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;

public interface IAdminRepository
{
    //Finder en admin udfra email
    Admin? GetByEmail(string email);
}