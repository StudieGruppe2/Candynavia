using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;
// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder mongoDB og Memory skal have

public interface IMeetingRequestRepository
{
    //Henter en request udfra dens id og returnerer null, hvis forespørgslen ikke findes
    MeetingRequest? GetById(string meetingRequestId);
    
    // Gemmer og returnerer den oprettede mødeforespørgsel
    MeetingRequest Add(MeetingRequest meetingRequest);

    //henter mødeforespørgsler udfra sælgerens id
    List<MeetingRequest> GetMyRequests(string salesPersonId);
    
    //Opdatere statussen på mødeforespørgslen
    bool UpdateStatus(string meetingRequestId, string requestStatus);

    //opdatere det tilhørende timeslot til en mødeforespørgsel
    bool UpdateTimeSlot(string meetingRequestId, string newTimeSlotId);

    //Tilføjer en mailnotifikation til mødeforespørgslens mailhistorik
    bool AddEmailNotification(string meetingRequestId, EmailNotification notification);
    
    // afslutter et møde efter det er afholdt og gemmer sælgerens notat og sætter status til completed
    bool CompleteMeetingRequest(string meetingRequestId, string? note);

    //sletter en sælgers mødeforespørgsler - bruges når man sletter en sælger i systemet
    void DeleteMeetingRequestsBySalesPerson(string salesPersonId);
}