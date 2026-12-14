using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class SalesPersonRepositoryMongoDB : ISalesPersonRepository
{
    // Reference til samlingen "SalesPersons" i MongoDB.
    private readonly IMongoCollection<SalesPerson> salesPersonCollection;


    /*Forbindelse til MongoDb*/
    // Dependency Injection gennem constructoren
    public SalesPersonRepositoryMongoDB(IConfiguration configuration)
    {
        //Henter connection string fra applikationens konfiguration
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        //Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        //Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        //Henter den collection, som repositoriet arbejder med
        salesPersonCollection = database.GetCollection<SalesPerson>("SalesPersons");
    }


    /* Henter en sælger ud fra Id*/
    public SalesPerson? GetSalesPersonById(string salesPersonId)
    {
        //Returnerer det første dokument, hvor SalesPerson_Id matcher det modtagne Id eller null hvis dokumentet ikke findes
        return salesPersonCollection.Find(s => s.SalesPerson_Id == salesPersonId).FirstOrDefault();
    }


    /* Henter en sælger ud fra e-mail*/
    public SalesPerson? GetByEmail(string email)
    {
        //Returnerer det første dokument, hvor Email matcher den modtagne e-mail, eller null, hvis dokumentet ikke findes
        return salesPersonCollection.Find(s => s.Email == email).FirstOrDefault();
    }


    /* Henter alle sælgere*/
    public List<SalesPerson> GetAllSalesPersons()
    {
        //Henter alle dokumenter i samlingen og returnerer dem som en liste, som kan være tom
        return salesPersonCollection.Find(s => true).ToList();
    }


    /*Opretter en ny sælger*/
    public SalesPerson CreateSalesPerson(SalesPerson salesPerson)
    {
        //Nulstiller Id'et, så et eventuelt ID fra frontend ikke anvendes
        salesPerson.SalesPerson_Id = null;

        //Indsætter objektet som et dokument i MongoDB
        //MongoDB-driveren genererer et ObjectId, når modellen er konfigureret til det
        salesPersonCollection.InsertOne(salesPerson);

        //Returnerer det oprettede objekt
        return salesPerson;
    }


    /* Opdaterer en sælgers oplysninger */
    public bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson)
    {
        // Opretter et filter, der finder sælgeren ud fra Id
        FilterDefinition<SalesPerson> filter =
            Builders<SalesPerson>.Filter.Eq(s => s.SalesPerson_Id, salesPersonId);

        // Opdaterer kun de felter, administratoren kan redigere
        // Stilling og adgangskode opdateres ikke, da de kun kan angives ved oprettelse (se SalesPersonWindow)
        UpdateDefinition<SalesPerson> update = Builders<SalesPerson>.Update
            .Set(s => s.Name, salesPerson.Name)
            .Set(s => s.Email, salesPerson.Email)
            .Set(s => s.Phone, salesPerson.Phone)
            .Set(s => s.Region, salesPerson.Region);

        // Opdaterer dokumentet i MongoDB og gemmer resultatet
        UpdateResult result = salesPersonCollection.UpdateOne(filter, update);

        // Returnerer true, hvis sælgeren blev fundet
        return result.MatchedCount > 0;
    }


    /*Sletter en sælger*/
    public bool DeleteSalesPerson(string salesPersonId)
    {
        //Sletter dokumentet, hvor SalesPerson_Id matcher det modtagne Id, og gemmer resultatet af operationen
        DeleteResult result = salesPersonCollection.DeleteOne(s => s.SalesPerson_Id == salesPersonId);

        //Returnerer true, hvis et dokument blev slettet, ellers false
        return result.DeletedCount > 0;
    }
}