using System.Text.Json;
using Core;

namespace Backend.Repositories;

public class AdminRepositoryMemory : IAdminRepository
{
    //Gemmer administratorerne i hukommelsen i stedet for i en database
    //Listen bliver kun læst og aldrig ændret, så der er ikke brug for lock som i de andre Memory-repositories
    private readonly List<Admin> admins;

    /*Initialisering af repositoriet og indlæsning af testdata*/
    public AdminRepositoryMemory()
    {
        //Læser testdata fra Data/admins.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "admins.json"));

        //Omdanner JSON-data til en liste af Admin-objekter - Hvis resultatet er null, oprettes en tom liste
        admins = JsonSerializer.Deserialize<List<Admin>>(json) ?? new List<Admin>();
    }

    /*Henter en administrator ud fra e-mail*/
    public Admin? GetByEmail(string email)
    {
        //Returnerer det første objekt, hvor Email matcher den modtagne e-mail eller null hvis objektet ikke findes
        return admins.FirstOrDefault(a => a.Email == email);
    }
}