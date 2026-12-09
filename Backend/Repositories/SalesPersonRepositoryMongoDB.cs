using Core;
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
    public SalesPerson? GetSalesPersonById(string salesPersonId)
    {
        //finder den første eller null sælger hvis id matcher det modtagne id
        return salesPersonCollection.Find(s => s.SalesPerson_Id == salesPersonId).FirstOrDefault();
    }

    
    
    /*finder sælger udfra email og returnere et salesperson objekt eller null*/
    public SalesPerson? GetByEmail(string email)
    {
        //søger efter en sælger hvis email property matcher den modtagne email og returnere det første match eller null
        return salesPersonCollection.Find(s => s.Email == email).FirstOrDefault();
    }
    
    
    /*henter alle sælgere*/
    public  List<SalesPerson> GetAllSalesPersons()
    {
        return salesPersonCollection.Find(p=>true).ToList();
    }

    
    
    /*opretter en ny sælger*/
    public SalesPerson CreateSalesPerson(SalesPerson salesPerson)
    {
        //nulstiller hvis der skulle blive sendt et id med fra frontend
        salesPerson.SalesPerson_Id = null;

        //Gemmer sælgeren i MongoDB, hvor driveren automatisk genererer et ObjectId
        salesPersonCollection.InsertOne(salesPerson);

        //Returnerer den oprettede sælger
        return salesPerson; 
    }

    
    
    /*Opdaterer en sælgers oplysninger*/
    public bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson)
    {
        //Bygger én opdatering med flere felter - Set kan kædes sammen
        UpdateDefinition<SalesPerson> update = Builders<SalesPerson>.Update
            .Set(s => s.Name, salesPerson.Name)
            .Set(s => s.Email, salesPerson.Email)
            .Set(s => s.Phone, salesPerson.Phone)
            .Set(s => s.Password, salesPerson.Password);

        //UpdateOne fordi vi kun opdaterer én sælger - den med det rigtige id
        UpdateResult result = salesPersonCollection.UpdateOne(s => s.SalesPerson_Id == salesPersonId, update);

        //MatchedCount er 0 hvis sælgeren ikke findes
        return result.MatchedCount > 0;
    }

    
    
    /*sletter en sælger*/
    public bool DeleteSalesPerson(string salesPersonId)
    {
        DeleteResult result = salesPersonCollection.DeleteOne(s => s.SalesPerson_Id == salesPersonId);
       
        return result.DeletedCount > 0;
    }
}