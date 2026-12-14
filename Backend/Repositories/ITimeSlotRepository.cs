using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;

//Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder TimeSlotRepositoryMongoDB og TimeSlotRepositoryMemory skal have
public interface ITimeSlotRepository
{
    // Henter et mødetidspunkt ud fra Id - returnerer null, hvis mødetidspunktet ikke findes
    TimeSlot? GetTimeSlotById(string timeSlotId);

    //Henter en sælgers ledige mødetidspunkter, der ligger i fremtiden - bruges når kunden vælget et tidspunkt.
    List<TimeSlot> GetAvailableTimeSlots(string salesPersonId);
    
    //Reserverer et mødetidspunkt, hvis det stadig er ledigt og ligger i fremtiden
    bool ReserveTimeSlot(string timeSlotId);
    
    // Henter alle en sælgers mødetidspunkter uanset status + også tidligere, så sælgeren kan se tilbage i kalenderen
    List<TimeSlot> GetAllTimeSlotsBySalesPerson(string salesPersonId);

    // Opretter et nyt mødetidspunkt - returnerer null, hvis det overlapper et eksisterende tidspunkt hos sælgeren
    TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot);

    // Ændrer status fra currentStatus til newStatus - retunerer kun true, hvis mødetidspunktet har den forventende nuværende status
    bool UpdateStatus(string timeSlotId, string Currentstatus,  string newStatus);
    
    // Sletter alle mødetidspunkter tilknyttet en sælger - bruges når en sælger slettes
    void DeleteTimeSlotsBySalesPerson(string salesPersonId);

}