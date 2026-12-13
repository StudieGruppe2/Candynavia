using System.Text.Json;
using Core;

namespace Backend.Repositories;

public class AdminRepositoryMemory : IAdminRepository
{
    //Gemmer administratorerne i hukommelsen i stedet for i en database
    private readonly List<Admin> admins;


    /*Initialisering af repositoriet og indlæsning af testdata*/
    public AdminRepositoryMemory()
    {
        //Læser testdata fra Data/admins.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "admins.json"));

        //Omdanner JSON-data til en liste af Admin-objekter - Hvis resultatet er null, oprettes en tom liste
        admins = JsonSerializer.Deserialize<List<Admin>>(json) ?? new List<Admin>();
    }


    /*Henter en administrator ud fra Id*/
    public Admin? GetById(string adminId)
    {
        //Returnerer det første objekt, hvor Admin_Id matcher det modtagne Id, eller null, hvis objektet ikke findes
        return admins.FirstOrDefault(a => a.Admin_Id == adminId);
    }


    /*Henter en administrator ud fra e-mail*/
    public Admin? GetByEmail(string email)
    {
        //Returnerer det første objekt, hvor Email matcher den modtagne e-mail eller null hvis objektet ikke findes
        return admins.FirstOrDefault(a => a.Email == email);
    }
}