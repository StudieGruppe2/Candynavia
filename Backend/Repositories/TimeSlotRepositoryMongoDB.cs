using Core;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
namespace Backend.Repositories;

public class TimeSlotRepositoryMongoDB : ITimeSlotRepository
{
    //Forbindelsen til samlingen "TimeSlots" i mongoDB
    private readonly IMongoCollection<TimeSlot> timeSlotCollection;

    /*Forbindelse til MongoDB*/
    //Constructoren køres når repositoriet bliver oprettet
    public TimeSlotRepositoryMongoDB(IConfiguration configuration)
    {
        // Henter connection string fra User Secrets
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        // Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        // Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        // Henter den collection, som repositoryet arbejder med
        timeSlotCollection = database.GetCollection<TimeSlot>("TimeSlots");
    }
  
    
    
    /*Henter et specifikt mødetidspunkt udfra dets id*/
    public TimeSlot? GetTimeSlotById(string timeSlotId)
    {
        return timeSlotCollection.Find(t => t.TimeSlot_Id == timeSlotId).FirstOrDefault();
    }
    
    
    
    /*Henter en sælgers ledige og fremtidige mødetidspunkter*/
    public List<TimeSlot> GetAvailableTimeSlots(string salesPersonId)
    {
            return timeSlotCollection.Find(t =>
                t.SalesPerson_Id == salesPersonId &&
                t.TimeSlotStatus == "Available" &&
                t.StartTime > DateTime.UtcNow).ToList();
    } 
    
    
    
    /*Reserverer et mødetidspunkt, hvis det stadig er ledigt*/
    public bool ReserveTimeSlot(string timeSlotId)
    {
        //Finder tidspunktet, hvis alle tre betingelser er opfyldt: tid i fremtiden, tidspunkt tilhøre valgt sælger og har status available
        FilterDefinition<TimeSlot> filter = Builders<TimeSlot>.Filter.And(
                Builders<TimeSlot>.Filter.Eq(t => t.TimeSlot_Id, timeSlotId),
                Builders<TimeSlot>.Filter.Eq(t => t.TimeSlotStatus, "Available"),
                Builders<TimeSlot>.Filter.Gt(t => t.StartTime, DateTime.UtcNow)
            );

        //en definition som siger at tidspunktets status skal ændres til Reserved
        UpdateDefinition<TimeSlot> update = Builders<TimeSlot>.Update.Set(t => t.TimeSlotStatus, "Reserved");

        //Opdaterer tidspunktet i MongoDB
        UpdateResult result = timeSlotCollection.UpdateOne(filter, update);

        //ModifiedCount angiver antallet af ændrede dokumenter i MongoDB.
        //Hvis tidspunktet allerede er reserveret, opfyldes filteret ikke og ModifiedCount bliver 0. så forhindres dobbeltbooking af samme TimeSlot
        return result.ModifiedCount == 1; 
                                          
    }
    
    
    
    /*henter alle timeslots til en sælger - også ældre så de kan se tilbage i deres kalender*/
    public List<TimeSlot> GetAllTimeSlotsBySalesPerson(string salesPersonId)
    {
        //søger i mongodb efter dokumenter hvor salesperson id matcher det modtagne id og tilsøger det til en liste og returnere en liste af timeslot objekter
        return timeSlotCollection.Find(t => t.SalesPerson_Id == salesPersonId).ToList();
    }

    
    
    /*opretter et nyt timeslot og returnere null eller det nye objekt*/
    public TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot)
    {
        // Undersøger, om sælgeren allerede har et TimeSlot inden for det valgte tidsrum - alle 3 betingelser skal være opfyldt
        bool overlaps = timeSlotCollection.Find(t =>
            t.SalesPerson_Id == timeSlot.SalesPerson_Id &&
            t.StartTime < timeSlot.EndTime &&
            t.EndTime > timeSlot.StartTime
        ).Any(); //returnere true hvis mindst et match findes

        //kontrollere om der er fundet et overlappende timeslot
        if (overlaps)
        {
            return null; //returnere null til controlleren da tidpsunktet ikke kan oprettes
        }

        // Nulstiller Id, så MongoDB-driveren genererer et ObjectId
        timeSlot.TimeSlot_Id = null;

        //indsætter timeslot objektet som et dokument i mongodb
        timeSlotCollection.InsertOne(timeSlot);

        //returnerer det oprettede timeslot objekt til controlleren
        return timeSlot;
    }
    
    
    
    /*opdaterer status på et eksisterende timeslot*/
    public bool UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        //opretter et filter med to betingelser - timeslot id skal matche det modtagne id og timeslottets nuværende status skal matche de forventede status
        FilterDefinition<TimeSlot> filter = Builders<TimeSlot>.Filter.And(Builders<TimeSlot>.Filter.Eq(t => t.TimeSlot_Id, timeSlotId), Builders<TimeSlot>.Filter.Eq(t => t.TimeSlotStatus, currentStatus));

        //definerer at timeslotstatus skal ændres til den nye status
        UpdateDefinition<TimeSlot> update = Builders<TimeSlot>.Update.Set(t => t.TimeSlotStatus, newStatus);

        //opdaterer det dokument i mongodb som matcher filteret og gemmer resultatet af opdateringen
        UpdateResult result = timeSlotCollection.UpdateOne(filter, update);
        
        //returnere true hvis præcis et dokument blev ændret ellers returneres false
        return result.ModifiedCount == 1;
    }
}