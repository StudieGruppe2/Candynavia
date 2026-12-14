using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;

// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder mongoDB og Memory skal have
public interface IMeetingRequestRepository
{
    //Henter en request udfra dens id og returnerer null, hvis forespørgslen ikke findes
    MeetingRequest? GetById(string meetingRequest_Id);
    
    // Gemmer og returnerer den oprettede mødeforespørgsel
    MeetingRequest Add(MeetingRequest meetingRequest);

    List<MeetingRequest> GetMyRequests(string salesPersinId);
    bool UpdateStatus(string meetingRequestId, string RequestStatus);

    bool UpdateTimeSlot(string meetingRequestId, string newTimeslotId);

    bool AddEmailNotification(string meetingRequestId, EmailNotification notification);
    
    //afslutter et møde efter det er afholdt
    bool CompleteMeetingRequest(string meetingRequestId, string? note);

    void DeleteMeetingRequestsBySalesPerson(string salesPersonId);
}