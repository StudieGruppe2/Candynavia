using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class AdminRepositoryMongoDB : IAdminRepository
{
    // Reference til samlingen "Admins" i MongoDB.
    private readonly IMongoCollection<Admin> adminCollection;


    /*Forbindelse til MongoDB */
    //Dependency Injection gennem constructoren
    public AdminRepositoryMongoDB(IConfiguration configuration)
    {
        //Henter connection string fra applikationens konfiguration
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        //Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        //Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        //Henter den collection, som repositoriet arbejder med
        adminCollection = database.GetCollection<Admin>("Admins");
    }


    /*Henter en administrator ud fra Id*/
    public Admin? GetById(string adminId)
    {
        //Returnerer det første dokument, hvor Admin_Id matcher det modtagne Id, eller null, hvis dokumentet ikke findes
        return adminCollection.Find(a => a.Admin_Id == adminId).FirstOrDefault();
    }


    /*Henter en administrator ud fra e-mail*/
    public Admin? GetByEmail(string email)
    {
        //Returnerer det første dokument, hvor Email matcher den modtagne e-mail, eller null, hvis dokumentet ikke findes.
        return adminCollection.Find(a => a.Email == email).FirstOrDefault();
    }
}