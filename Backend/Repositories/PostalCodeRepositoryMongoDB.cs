using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class PostalCodeRepositoryMongoDB : IPostalCodeRepository
{
    // Reference til samlingen "PostalCodeAreas" i MongoDB.
    private readonly IMongoCollection<PostalCodeArea> postalCodeCollection;


    /*Forbindelse til MongoDB*/
    //Dependency Injection gennem constructoren
    public PostalCodeRepositoryMongoDB(IConfiguration configuration)
    {
        //Henter connection string fra applikationens konfiguration
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        //Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        //Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        //Henter den collection, som repositoriet arbejder med
        postalCodeCollection = database.GetCollection<PostalCodeArea>("PostalCodeAreas");
    }


    /*Henter et postnummerområde ud fra Id*/
    public PostalCodeArea? GetById(string postalCodeAreaId)
    {
        //Returnerer det første dokument, hvor PostalCodeArea_Id matcher
        //det modtagne Id, eller null, hvis dokumentet ikke findes
        return postalCodeCollection.Find(p => p.PostalCodeArea_Id == postalCodeAreaId).FirstOrDefault();
    }


    /*Henter et postnummerområde ud fra postnummer*/
    public PostalCodeArea? GetByPostalCode(string postalCode)
    {
        //Returnerer det første dokument, hvor PostalCode matcher det modtagne postnummer, eller null, hvis dokumentet ikke findes
        return postalCodeCollection.Find(p => p.PostalCode == postalCode).FirstOrDefault();
    }


    /* Henter alle postnummerområder */
    public List<PostalCodeArea> GetAllPostalCodeAreas()
    {
        //Henter alle dokumenter i samlingen og returnerer dem som en liste, som kan være tom
        return postalCodeCollection.Find(p => true).ToList();
    }


    /*Henter alle postnummerområder tilknyttet en bestemt sælger*/
    public List<PostalCodeArea> GetPostalCodeBySalesPerson(string salesPersonId)
    {
        //Finder alle dokumenter, hvor SalesPerson_Id matcher det modtagne Id, og returnerer dem som en liste, som kan være tom
        return postalCodeCollection.Find(p => p.SalesPerson_Id == salesPersonId).ToList();
    }


    /*Opretter et nyt postnummerområde*/
    public PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        //Nulstiller Id'et, så et eventuelt Id fra frontend ikke anvendes
        postalCodeArea.PostalCodeArea_Id = null;

        //Indsætter objektet som et dokument i MongoDB
        //MongoDB-driveren genererer et ObjectId, når modellen er konfigureret til det
        postalCodeCollection.InsertOne(postalCodeArea);

        //Returnerer det oprettede objekt
        return postalCodeArea;
    }


    /*Tildeler eller fjerner tilknytningen mellem et postnummerområde og en sælger*/
    public bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId)
    {
        //Opretter et filter, der finder postnummerområdet ud fra Id
        FilterDefinition<PostalCodeArea> filter = Builders<PostalCodeArea>.Filter.Eq(p => p.PostalCodeArea_Id, postalCodeAreaId);

        //Definerer, at SalesPerson_Id skal ændres til det modtagne sælger-Id
        //Hvis salesPersonId er null, fjernes tilknytningen til sælgeren
        UpdateDefinition<PostalCodeArea> update = Builders<PostalCodeArea>.Update.Set(p => p.SalesPerson_Id, salesPersonId);

        //Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = postalCodeCollection.UpdateOne(filter, update);

        //returnerer true, hvis et dokument matcher filteret ellers false
        return result.MatchedCount > 0;
    }
    
    /*Frigiver alle postnummerområder tilknyttet en sælger*/
    public void RemovePostalCodesBySalesPerson(string salesPersonId)
    {
        // Opretter et filter, der finder alle postnummerområder tilknyttet sælgeren
        FilterDefinition<PostalCodeArea> filter = Builders<PostalCodeArea>.Filter.Eq(p => p.SalesPerson_Id, salesPersonId);

        // Fjerner tilknytningen til sælgeren ved at sætte SalesPerson_Id til null
        UpdateDefinition<PostalCodeArea> update = Builders<PostalCodeArea>.Update.Set(p => p.SalesPerson_Id, null);

        // Opdaterer alle dokumenter der matcher filteret
        postalCodeCollection.UpdateMany(filter, update);
    }


    /* Sletter et postnummerområde */
    public bool DeletePostalCodeArea(string postalCodeAreaId)
    {
        // Sletter dokumentet, hvor PostalCodeArea_Id matcher det modtagne ID,
        // og gemmer resultatet af operationen.
        DeleteResult result = postalCodeCollection.DeleteOne(p => p.PostalCodeArea_Id == postalCodeAreaId);

        // Returnerer true, hvis et dokument blev slettet, ellers false.
        return result.DeletedCount > 0;
    }
}