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
        return ;
    }

    
    
    /*opretter en ny sælger*/
    public SalesPerson CreateSalesPerson(SalesPerson salesPerson)
    {
        return 
    }

    
    
    /*opdatere en sælgers oplysninger*/
    public bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson)
    {
        return
    }

    
    
    /*sletter en sælger*/
    public bool DeleteSalesPerson(string salesPersonId)
    {
        return
    }
}