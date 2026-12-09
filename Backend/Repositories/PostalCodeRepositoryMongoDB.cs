using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class PostalCodeRepositoryMongoDB : IPostalCodeRepository
{
    //Forbindelsen til samlingen "PostalCodeAreas" i mongoDB
    private readonly IMongoCollection<PostalCodeArea> postalCodeCollection;

    /*Forbindelse til MongoDB-*/
    //Constructoren køres når repositoriet bliver oprettet
    public PostalCodeRepositoryMongoDB(IConfiguration configuration)
    {
        // Henter connection string fra User Secrets
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        // Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        // Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        // Henter den collection, som repositoryet arbejder med
        postalCodeCollection = database.GetCollection<PostalCodeArea>("PostalCodeAreas");
    }
    
    //Henter et specifikt postnummer
    public PostalCodeArea? GetByPostalCode(string postalCode)
    {
        // Returnerer postnummerområdet eller null, hvis det ikke findes
        return postalCodeCollection.Find(p => p.PostalCode == postalCode).FirstOrDefault();
    }  
    
    /*Henter alle postnummerområder*/
    public List<PostalCodeArea> GetAllPostalCodeAreas()
    {
        return
    } 
    
    /*Henter alle postnummerområder, der er tildelt en bestemt sælger*/
    public List<PostalCodeArea> GetPostalCodeBySalesPerson(int salesPersonId)
    {
        return
    } 
    
    /*Opretter et nyt postnummerområde*/
    public PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        return
    }

    /*Tildeler et postnummerområde til en sælger - null fjerner tildelingen*/
    public bool SetSalesPersonsPostalCodeArea(int postalCodeAreaId, int? salesPersonId)
    {
        return 
    } 
    
    /*Sletter et postnummerområde*/
    public bool DeletePostalCodeArea(int postalCodeAreaId)
    {
        return
    }

}