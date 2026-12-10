using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class AdminRepositoryMongoDB : IAdminRepository
{
    //Forbindelsen til samlingen "TimeSlots" i mongoDB
    private readonly IMongoCollection<Admin> adminCollection;

    /*Forbindelse til MongoDB*/
    //Constructoren køres når repositoriet bliver oprettet
    public AdminRepositoryMongoDB(IConfiguration configuration)
    {
        // Henter connection string fra User Secrets
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        // Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        // Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        // Henter den collection, som repositoryet arbejder med
        adminCollection = database.GetCollection<Admin>("Admins");
    }

    /*finder en admin udfra email*/
    public Admin? GetByEmail(string email)
    {
        //søger efter en admin hvis email matcher den modtagne email og returnere det første match eller null
        return  adminCollection.Find(a => a.Email == email).FirstOrDefault();
    }
    
    /*finder en admin udfra id*/
    public Admin? GetById(string adminId)
    {
        //finder den første eller null admin hvis id matcher det modtagne id
        return adminCollection.Find(a => a.Admin_Id == adminId).FirstOrDefault();
    } 
}