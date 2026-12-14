using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;
// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder AdminRepositoryMongoDB og AdminRepositoryMemory skal have

public interface IAdminRepository
{
    // Finder en administrator ud fra e-mail - returnerer null, hvis administratoren ikke findes
    // Bruges ved login (LoginController)
    Admin? GetByEmail(string email);
}


  
