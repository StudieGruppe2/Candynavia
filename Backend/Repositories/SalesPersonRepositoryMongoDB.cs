using Core;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace Backend.Repositories;

public class SalesPersonRepositoryMongoDB : ISalesPersonRepository
{
    //Forbindelsen til samlingen "SalesPersons" i mongoDB
    private readonly IMongoCollection<SalesPerson> salesPersonCollection;

    /*Forbindelse til MongoDB*/
    //Constructoren køres når repositoriet bliver oprettet
    public SalesPersonRepositoryMongoDB(IConfiguration configuration)
    {
        // Henter connection string fra User Secrets
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        // Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        // Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        // Henter den collection, som repositoryet arbejder med
        salesPersonCollection = database.GetCollection<SalesPerson>("SalesPersons");
    }


    /*Hent sælger udfra id*/
    public SalesPerson? GetSalesPersonById(int salesPersonId)
    {
        return salesPersonCollection.Find(s => s.SalesPerson_Id == salesPersonId).FirstOrDefault();
    }

    /*finder sælger udfra email*/
    public SalesPerson? GetByEmail(string email)
    {
        return salesPersonCollection.Find(s => s.Email == email).FirstOrDefault();
    }
}