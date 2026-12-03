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
    public List<TimeSlot> GetAvailableTimeSlots(int salesPersonId)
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
    public List<TimeSlot> GetAllTimeSlotsBySalesPerson(int salesPersonId)
    {
        return timeSlotCollection.Find(t => t.SalesPerson_Id == salesPersonId).ToList();
    }

    /*opretter et nyt timeslot*/
    public TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot)
    {
        // Undersøger, om sælgeren allerede har et TimeSlot
        // inden for det valgte tidsrum
        bool overlaps = timeSlotCollection.Find(t =>
            t.SalesPerson_Id == timeSlot.SalesPerson_Id &&
            t.StartTime < timeSlot.EndTime &&
            t.EndTime > timeSlot.StartTime
        ).Any();

        if (overlaps)
        {
            return null;
        }

        // Nulstiller ID, så MongoDB-driveren genererer et ObjectId
        timeSlot.TimeSlot_Id = null;

        // Gemmer tidspunktet i databasen
        timeSlotCollection.InsertOne(timeSlot);

        return timeSlot;
    }
    
    
    /*giver timeslot en ny status*/
    public bool UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        FilterDefinition<TimeSlot> filter = Builders<TimeSlot>.Filter.And(Builders<TimeSlot>.Filter.Eq(t => t.TimeSlot_Id, timeSlotId), Builders<TimeSlot>.Filter.Eq(t => t.TimeSlotStatus, currentStatus));

        UpdateDefinition<TimeSlot> update = Builders<TimeSlot>.Update.Set(t => t.TimeSlotStatus, newStatus);

        UpdateResult result = timeSlotCollection.UpdateOne(filter, update);

        return result.ModifiedCount == 1;
    }
}