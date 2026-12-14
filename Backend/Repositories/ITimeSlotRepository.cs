using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;

//Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder TimeSlotRepositoryMongoDB og TimeSlotRepositoryMemory skal have
public interface ITimeSlotRepository
{
    //Henter et specifikt mødetidspunkt ud fra dets ID
    TimeSlot? GetTimeSlotById(string timeSlotId);

    //Henter alle ledige mødetidspunkter for en bestemt sælger
    List<TimeSlot> GetAvailableTimeSlots(string salesPersonId);
    
    //Reserverer et mødetidspunkt, hvis det stadig er ledigt
    //Returnerer true ved succes og ellers false
    bool ReserveTimeSlot(string timeSlotId);
    
    List<TimeSlot> GetAllTimeSlotsBySalesPerson(string salesPersonId);

    TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot);

    bool UpdateStatus(string timeSlotId, string Currentstatus,  string newStatus);

    void DeleteTimeSlotsBySalesPerson(string salesPersonId);

}