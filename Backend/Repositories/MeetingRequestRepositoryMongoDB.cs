using Core;
using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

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
        //nulstiller hvis der skulle blive sendt et id med fra frontend, så driveren står for at genererer et nyt ObjectId
        meetingRequest.MeetingRequest_Id = null;
        
        // Gemmer forespørgslen i MongoDB, hvor driveren automatisk genererer et ObjectId
        meetingRequestCollection.InsertOne(meetingRequest);

        // Returnerer den oprettede forespørgsel
        return meetingRequest;
    }

    /*henter alle sælgerens forespørgsler*/
    public List<MeetingRequest> GetMyRequests(int salesPersonId)
    {
        return meetingRequestCollection.Find(s => s.SalesPerson_Id == salesPersonId).ToList(); //ToList fordi vi skal have alle forespørgslerne
    }

    /*opdatere statussen på forespørgslen*/
    public bool UpdateStatus(string meetingRequestId, string status)
    {
       FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);
       
       UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Set(s => s.Status, status);

       UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

       return result.MatchedCount > 0;
    }

    /*giver mødeforespørgslen et nyt timelsot id*/
    public bool UpdateTimeSlot(string meetingRequestId, string newTimeslotId)
    {
        FilterDefinition<MeetingRequest> filter = Builders<MeetingRequest>.Filter.Eq(m => m.MeetingRequest_Id, meetingRequestId);

        UpdateDefinition<MeetingRequest> update = Builders<MeetingRequest>.Update.Set(t => t.TimeSlot_Id, newTimeslotId);
        
        UpdateResult result = meetingRequestCollection.UpdateOne(filter, update);

        return result.MatchedCount > 0;
    }
}