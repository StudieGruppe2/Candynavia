using Core;
using MongoDB.Driver;

namespace Backend.Repositories;

public class MeetingRequestRepositoryMongoDB : IMeetingRequestRepository
{
    // Reference til samlingen "MeetingRequests" i MongoDB.
    private readonly IMongoCollection<MeetingRequest> meetingRequestCollection;


    /* Forbindelse til MongoDB */
    // Dependency Injection gennem constructoren
    public MeetingRequestRepositoryMongoDB(IConfiguration configuration)
    {
        //Henter connection string fra applikationens konfiguration
        string connectionString = configuration["MongoDB:ConnectionString"]!;

        //Opretter en klient til kommunikation med MongoDB
        MongoClient client = new MongoClient(connectionString);

        //Vælger databasen
        IMongoDatabase database = client.GetDatabase("CandynaviaDB");

        //Henter den collection, som repositoriet arbejder med
        meetingRequestCollection = database.GetCollection<MeetingRequest>("MeetingRequests");
    }


    
    /*Henter en mødeforespørgsel ud fra Id*/
    public MeetingRequest? GetById(string meetingRequestId)
    {
        //Returnerer det første dokument, hvor MeetingRequest_Id matcher det modtagne Id eller null, hvis dokumentet ikke findes
        return meetingRequestCollection.Find(m => m.MeetingRequest_Id == meetingRequestId).FirstOrDefault();
    }


    
    /*Opretter en ny mødeforespørgsel*/
    public MeetingRequest Add(MeetingRequest meetingRequest)
    {
        //Nulstiller Id'et, så et eventuelt Id fra frontend ikke anvendes
        meetingRequest.MeetingRequest_Id = null;

        //Indsætter objektet som et dokument i MongoDB
        //MongoDB-driveren genererer et ObjectId, når modellen er konfigureret til det
        meetingRequestCollection.InsertOne(meetingRequest);

        //returnerer det oprettede objekt
        return meetingRequest;
    }


    
    /*Henter alle mødeforespørgsler tilknyttet en bestemt sælger*/
    public List<MeetingRequest> GetMyRequests(string salesPersonId)
    {
        //Finder alle dokumenter, hvor SalesPerson_Id matcher det modtagne Id, og returnerer dem som en liste som kan være tom
        return meetingRequestCollection.Find(m => m.SalesPerson_Id == salesPersonId).ToList();
    }

    

    /*Opdaterer statussen på en mødeforespørgsel*/
    public bool UpdateStatus(string meetingRequestId, string requestStatus)
    {
        //Opretter et filter, der finder mødeforespørgslen ud fra Id
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        //Definerer, at RequestStatus skal ændres til den modtagne status
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Set(m => m.RequestStatus, requestStatus);

        //Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        //Returnerer true, hvis et dokument matcher filteret, ellers false
        return result.MatchedCount > 0;
    }

    

    /*Opdaterer mødeforespørgslens reference til et nyt mødetidspunkt*/
    public bool UpdateTimeSlot(string meetingRequestId, string newTimeSlotId)
    {
        // Opretter et filter, der finder mødeforespørgslen ud fra Id
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        // Definerer, at TimeSlot_Id skal ændres til det nye mødetidspunkts Id
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Set(m => m.TimeSlot_Id, newTimeSlotId);

        // Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        // Returnerer true, hvis et dokument matcher filteret, ellers false
        return result.MatchedCount > 0;
    }
    
    
    
    /* Tilføjer en mailnotifikation til en mødeforespørgsel */
    public bool AddEmailNotification(string meetingRequestId, EmailNotification notification)
    {
        // Opretter et filter, der finder mødeforespørgslen ud fra Id
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        // Anvender Push til at tilføje mailnotifikationen til det eksisterende array
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Push(m => m.EmailNotifications, notification);

        // Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        // Returnerer true, hvis dokumentet blev ændret, ellers false
        return result.MatchedCount > 0;
    }
    


    /*Afslutter en mødeforespørgsel og gemmer sælgerens notat*/
    public bool CompleteMeetingRequest(string meetingRequestId, string? note)
    {
        //Opretter et filter, der finder mødeforespørgslen ud fra Id
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        //Definerer, at RequestStatus skal ændres til Completed, og at sælgerens notat skal gemmes
        // Set-metoderne kædes sammen, så begge felter opdateres i samme databaseoperation
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update
            .Set(m => m.RequestStatus, "Completed")
            .Set(m => m.Note, note ?? ""); //Gemmer en tom string, hvis note er null

        //Opdaterer dokumentet i MongoDB og gemmer resultatet af operationen
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        //Returnerer true, hvis et dokument matcher filteret, ellers false
        return result.MatchedCount > 0;
    }
    
    
    
    /*Sletter alle mødeforespørgsler tilknyttet sælgeren*/
    public void DeleteMeetingRequestsBySalesPerson(string salesPersonId)
    {
        // Sletter alle dokumenter, hvor SalesPerson_Id matcher det modtagne Id
        meetingRequestCollection.DeleteMany(m => m.SalesPerson_Id == salesPersonId);
    }
}