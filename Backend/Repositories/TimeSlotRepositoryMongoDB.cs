using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class TimeSlotRepositoryMongoDB : ITimeSlotRepository
{
    // Reference til samlingen "TimeSlots" i MongoDB.
    private readonly IMongoCollection<TimeSlot> timeSlotCollection;


    /* Forbindelse til MongoDB */
    // Dependency Injection gennem constructoren
    public TimeSlotRepositoryMongoDB(IConfiguration configuration)
    {
        // Henter connection string fra applikationens konfiguration
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        // Opretter en klient til kommunikation med MongoDb
        MongoClient client = new MongoClient(connectionString);

        // Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        // Henter den collection, som repositoriet arbejder med
        timeSlotCollection = database.GetCollection<TimeSlot>("TimeSlots");
    }


    /*Henter et specifikt mødetidspunkt ud fra Id*/
    public TimeSlot? GetTimeSlotById(string timeSlotId)
    {
        //Returnerer det første dokument, hvor TimeSlot_Id matcher
        //det modtagne Id eller null hvis dokumentet ikke findes
        return timeSlotCollection.Find(t => t.TimeSlot_Id == timeSlotId).FirstOrDefault();
    }


    /*Henter en sælgers ledige og fremtidige mødetidspunkter*/
    public List<TimeSlot> GetAvailableTimeSlots(string salesPersonId)
    {
        // Finder alle dokumenter, der opfylder følgende tre betingelser:
        // 1. SalesPerson_Id matcher det modtagne sælger-Id
        // 2. Mødetidspunktet har statussen Available
        // 3. Starttidspunktet ligger i fremtiden
        // Returnerer dokumenterne som en liste, som kan være tom
        return timeSlotCollection.Find(t =>
            t.SalesPerson_Id == salesPersonId &&
            t.TimeSlotStatus == "Available" &&
            t.StartTime > DateTime.UtcNow).ToList();
    }


    /* Reserverer et mødetidspunkt, hvis det stadig er ledigt */
    public bool ReserveTimeSlot(string timeSlotId)
    {
        // Opretter et filter med tre betingelser:
        // 1. TimeSlot_Id skal matche det modtagne Id
        // 2. Mødetidspunktet skal have statussen Available
        // 3. Starttidspunktet skal ligge i fremtiden
        FilterDefinition<TimeSlot> filter = Builders<TimeSlot>.Filter.And(
            Builders<TimeSlot>.Filter.Eq(t => t.TimeSlot_Id, timeSlotId),
            Builders<TimeSlot>.Filter.Eq(t => t.TimeSlotStatus, "Available"),
            Builders<TimeSlot>.Filter.Gt(t => t.StartTime, DateTime.UtcNow)
        );

        // Definerer, at TimeSlotStatus skal ændres til Reserved
        UpdateDefinition<TimeSlot> update = Builders<TimeSlot>.Update.Set(t => t.TimeSlotStatus, "Reserved");

        // Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = timeSlotCollection.UpdateOne(filter, update);

        // Returnerer true, hvis præcis et dokument blev ændret, ellers false
        return result.ModifiedCount == 1;
    }


    /* Henter alle mødetidspunkter tilknyttet en bestemt sælger*/
    public List<TimeSlot> GetAllTimeSlotsBySalesPerson(string salesPersonId)
    {
        // Finder alle dokumenter, hvor SalesPerson_Id matcher det modtagne Id og returnerer dem som en liste, som kan være tom
        //Tidligere mødetidspunkter medtages også, så sælgeren kan se tilbage i kalenderen
        return timeSlotCollection.Find(t => t.SalesPerson_Id == salesPersonId).ToList();
    }


    /*Opretter et nyt mødetidspunkt */
    public TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot)
    {
        // Undersøger, om sælgeren allerede har et mødetidspunkt, der overlapper det ønskede tidsrum
        // Alle tre betingelser skal være opfyldt:
        // 1. Mødetidspunkterne tilhører samme sælger
        // 2. Det eksisterende starttidspunkt ligger før det nye sluttidspunkt
        // 3. Det eksisterende sluttidspunkt ligger efter det nye starttidspunkt
        // Any() returnerer true, hvis mindst ét dokument matcher betingelserne
        bool overlaps = timeSlotCollection.Find(t =>
            t.SalesPerson_Id == timeSlot.SalesPerson_Id &&
            t.StartTime < timeSlot.EndTime &&
            t.EndTime > timeSlot.StartTime
        ).Any();

        // Returnerer null hvis det nye mødetidspunkt overlapper et eksisterende tidspunkt
        if (overlaps)
        {
            return null;
        }

        // Nulstiller ID'et, så et eventuelt ID fra frontend ikke anvendes
        timeSlot.TimeSlot_Id = null;

        //Indsætter objektet som et dokument i MongoDB
        //MongoDB-driveren genererer et ObjectId, når modellen er konfigureret til det
        timeSlotCollection.InsertOne(timeSlot);

        //Returnerer det oprettede objekt
        return timeSlot;
    }


    /* Opdaterer statussen på et eksisterende mødetidspunkt */
    public bool UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        // Opretter et filter med to betingelser:
        // 1. TimeSlot_Id skal matche det modtagne Id
        // 2. TimeSlotStatus skal matche den forventede nuværende status
        FilterDefinition<TimeSlot> filter = Builders<TimeSlot>.Filter.And(
            Builders<TimeSlot>.Filter.Eq(t => t.TimeSlot_Id, timeSlotId),
            Builders<TimeSlot>.Filter.Eq(t => t.TimeSlotStatus, currentStatus)
        );

        //Definere at TimeSlotStatus skal ændres til den modtagne nye status
        UpdateDefinition<TimeSlot> update = Builders<TimeSlot>.Update.Set(t => t.TimeSlotStatus, newStatus);

        //Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = timeSlotCollection.UpdateOne(filter, update);

        //Returnerer true, hvis præcis ét dokument blev ændret, ellers false
        return result.ModifiedCount == 1;
    }
    
    
    
    // Sletter alle mødetidspunkter tilknyttet sælgeren
    public void DeleteTimeSlotsBySalesPerson(string salesPersonId)
    {
        // Sletter alle dokumenter, hvor SalesPerson_Id matcher det modtagne Id
        timeSlotCollection.DeleteMany(t => t.SalesPerson_Id == salesPersonId);
    }
}