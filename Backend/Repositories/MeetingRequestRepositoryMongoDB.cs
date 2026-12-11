using Core;
using MongoDB.Driver;


namespace Backend.Repositories;

public class MeetingRequestRepositoryMongoDB : IMeetingRequestRepository
{
    // Forbindelsen til samlingen "MeetingRequests" i MongoDB
    private readonly IMongoCollection<MeetingRequest> meetingRequestCollection;

    /*Forbindelse til MongoDB*/
    public MeetingRequestRepositoryMongoDB(IConfiguration configuration)
    {
        // Henter connection string fra User Secrets
        string connectionString =
            configuration["MongoDB:ConnectionString"]!;

        // Opretter forbindelse til MongoDB
        MongoClient client = new MongoClient(connectionString);

        // Vælger databasen
        IMongoDatabase database =
            client.GetDatabase("CandynaviaDB");

        // Vælger collection
        meetingRequestCollection =
            database.GetCollection<MeetingRequest>("MeetingRequests");
    }



    /*Hent request ud fra ID*/
    public MeetingRequest? GetById(string meetingRequest_Id)
    {
        return meetingRequestCollection.Find(m => m.MeetingRequest_Id == meetingRequest_Id).FirstOrDefault();
    }



    /*Opret ny meetingRequest*/
    public MeetingRequest Add(MeetingRequest meetingRequest)
    {
        //nulstiller hvis der skulle blive sendt et id med fra frontend
        meetingRequest.MeetingRequest_Id = null;

        //Gemmer forespørgslen i MongoDB, hvor driveren automatisk genererer et ObjectId
        meetingRequestCollection.InsertOne(meetingRequest);

        //Returnerer den oprettede forespørgsel
        return meetingRequest;
    }



    /*henter alle sælgerens forespørgsler*/
    public List<MeetingRequest> GetMyRequests(string salesPersonId)
    {
        //finder alle mødeforespørgsler hvor salesperson id matcher den modtagne salesperson id og samler alle matchende dokumenter i en liste - den kan også være tom
        return meetingRequestCollection.Find(s => s.SalesPerson_Id == salesPersonId).ToList();
    }



    /*opdatere statussen på forespørgslen*/
    public bool UpdateStatus(string meetingRequestId, string RequestStatus)
    {
        //opretter et filter der finder mødeforespørgslen ud fra dens id
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        //definere at requeststatus skal ændres til den modtagne status
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Set(s => s.RequestStatus, RequestStatus);

        //opdaterer dokumentet i mongodb og gemmer resultatet af operationen
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        //returnere true hvis et dokument matcher filteret ellers returneres false
        return result.MatchedCount > 0;
    }



    /*giver mødeforespørgslen et nyt timelsot id*/
    public bool UpdateTimeSlot(string meetingRequestId, string newTimeslotId)
    {
        //opretter et filter som finder mødeforespørglsen ud fra dens id
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        //definerer at mødeforespørgslens timeslot id skal ændres til det nye timeslot id
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Set(t => t.TimeSlot_Id, newTimeslotId);

        //opdaterer mødeforespørgslen i mongodb og gemmer resultatet af operationen
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        //returnerer true hvis et dokument matcher filteret ellers returneres false
        return result.MatchedCount > 0;
    }



    /* Afslutter et møde efter det er afholdt */
    public bool CompleteMeetingRequest(string meetingRequestId, string? note)
    {
        // Opretter et filter der finder mødeforespørgslen ud fra dens ID
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        // Definerer at status og notat skal opdateres
        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.
            Set(m => m.RequestStatus, "Completed")
            .Set(m => m.Note, note);

        // Opdaterer mødeforespørgslen i MongoDB
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        // Returnerer true hvis en mødeforespørgsel matcher filteret
        return result.MatchedCount > 0;
    }
}
