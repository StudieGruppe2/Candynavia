using System.Text.Json;
using Core;
using MongoDB.Bson; //giver adgang til vores Object_Id

namespace Backend.Repositories;

public class MeetingRequestRepositoryMemory : IMeetingRequestRepository
{
    //Listen gemmer forespørgslerne i hukommelsen i stedet for en database
    private readonly List<MeetingRequest> meetingRequests;

    // Sikrer, at kun én forespørgsel ad gangen kan ændre listen
    private readonly object lockObject = new object();


    public MeetingRequestRepositoryMemory()
    {
        //Læser testdata fra Data/meetingrequests.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "meetingrequests.json"));
        meetingRequests = JsonSerializer.Deserialize<List<MeetingRequest>>(json) ?? new List<MeetingRequest>();
    }

    
    
    
    /*Hent request udfra id*/
    public MeetingRequest? GetById(string meetingRequest_Id) //TODO: burde vi også bruge lock her?
    {
        return meetingRequests.FirstOrDefault(m => m.MeetingRequest_Id == meetingRequest_Id);
    }

    
    
    /*Opret ny forespørgsel*/
    public MeetingRequest Add(MeetingRequest meetingRequest)
    {
        //Sikrer, at kun en ad gangen udfører denne kode
        lock (lockObject)
        {
            //Genererer et unikt ObjectId
            meetingRequest.MeetingRequest_Id = ObjectId.GenerateNewId().ToString(); //Genererer et nyt, unikt ObjectId og konverterer det til en string


            //Tilføjer forespørgslen til listen
            meetingRequests.Add(meetingRequest);

            return meetingRequest;
        }
    }

    
    
    public List<MeetingRequest> GetMyRequests(string salesPersonId)
    {

        return meetingRequests.Where(s => s.SalesPerson_Id == salesPersonId).ToList();

    }

    
    
    public bool UpdateStatus(string meetingRequestId, string RequestStatus)
    {
        MeetingRequest? meetingRequest = GetById(meetingRequestId);

        if (meetingRequest == null)
        {
            return false;
        }

        meetingRequest.RequestStatus = RequestStatus;

        return true;
    }

    
    
    public bool UpdateTimeSlot(string meetingRequestId, string newTimeslotId)
    {
        MeetingRequest? meetingRequest = GetById(meetingRequestId);

        if (meetingRequest == null)
        {
            return false;
        }

        meetingRequest.TimeSlot_Id = newTimeslotId;

        return true;
    }

    
    
    /* Afslutter et møde efter det er afholdt */
    public bool CompleteMeetingRequest(string meetingRequestId, string? note)
    {
        //Henter mødeforespørgslen ud fra Id
        MeetingRequest? meetingRequest = GetById(meetingRequestId);

        //Kontrollerer om mødeforespørgslen eksisterer
        if (meetingRequest == null)
        {
            return false;
        }

        //Opdaterer mødeforespørgslens status og notat
        meetingRequest.RequestStatus = "Completed";
        meetingRequest.Note = note;

        return true;
    }
}