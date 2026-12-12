using Core; //Gør det muligt at anvende domæneklasserne fra Core
using MongoDB.Driver; //Gør det muligt at anvende MongoDB-driverens klasser og interfaces

namespace Backend.Repositories;

//Implementerer IPostalCodeRepository og skal derfor implementere de metoder der er defineret i interfacet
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

        // Henter den collection som repositoryet arbejder med
        postalCodeCollection = database.GetCollection<PostalCodeArea>("PostalCodeAreas");
    }


    /*Henter et postnummerområde ud fra områdets Id
     Modtager postalCodeAreaId som parameter*/
    public PostalCodeArea? GetById(string postalCodeAreaId)
    {
        return postalCodeCollection.Find(p => p.PostalCodeArea_Id == postalCodeAreaId).FirstOrDefault();
    }
    
    
    
    //Henter et specifikt postnummer
    public PostalCodeArea? GetByPostalCode(string postalCode)
    {
        //Returnerer postnummerområdet eller null, hvis det ikke findes
        return postalCodeCollection.Find(p => p.PostalCode == postalCode).FirstOrDefault();
    }  
    
    
    
    /*Henter alle postnummerområder*/
    public List<PostalCodeArea> GetAllPostalCodeAreas()
    {
        return  postalCodeCollection.Find(p => true).ToList();
    } 
    
    
    
    /*Henter alle postnummerområder, der er tildelt en bestemt sælger*/
    public List<PostalCodeArea> GetPostalCodeBySalesPerson(string salesPersonId)
    {
        return postalCodeCollection.Find(s => s.SalesPerson_Id == salesPersonId).ToList();
    } 
    
    
    
    /*Opretter et nyt postnummerområde*/
    public PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        //nulstiller hvis der skulle blive sendt et id med fra frontend
        postalCodeArea.PostalCodeArea_Id = null;

        //Gemmer postnummeret i MongoDB, hvor driveren automatisk genererer et ObjectId
        postalCodeCollection.InsertOne(postalCodeArea);

        //Returnerer det oprettede postområde
        return postalCodeArea;
    }
    
    
    
    /*Tildeler eller fjerner et postnummerområde til en sælger - er salespersonid null fjernes referencen på postalcode*/
    public bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId)
    {
        //opretter et filter der finder postkodeområdet ud fra dens id
        FilterDefinition<PostalCodeArea> filter = Builders<PostalCodeArea>.Filter.Eq(p => p.PostalCodeArea_Id, postalCodeAreaId);

        //definere at salespersonid skal ændres til det modtagne salespersonid
        UpdateDefinition<PostalCodeArea> update = Builders<PostalCodeArea>.Update.Set(s => s.SalesPerson_Id, salesPersonId);

        //opdaterer dokumentet i mongodb og gemmer resultatet af operationen
        UpdateResult result = postalCodeCollection.UpdateOne(filter, update);

        //returnere true hvis et dokument matcher filteret ellers returneres false
        return result.MatchedCount > 0;
    }

    

    /*Sletter et postnummerområde*/
    public bool DeletePostalCodeArea(string postalCodeAreaId)
    {
        //sletter dokumentet i mongodb
        DeleteResult result = postalCodeCollection.DeleteOne(p  => p.PostalCodeArea_Id == postalCodeAreaId);
        
        //Returnere true hvis et dokument blev slettet
        return result.DeletedCount > 0;
    }

}