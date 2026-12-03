using Core;
using MongoDB.Bson.Serialization;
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
    } }