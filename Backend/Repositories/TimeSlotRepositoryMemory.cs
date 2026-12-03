using System.Text.Json;
using Core;
using MongoDB.Bson; //giver adgang til vores Object_Id


namespace Backend.Repositories;

public class TimeSlotRepositoryMemory : ITimeSlotRepository
{
    //Gemmer mødetidspunkterne i hukommelsen i stedet for en database
    private readonly List<TimeSlot> timeSlots;
    
    //låseobjekt som forhindrer konflikter ved samtidige reservationer
    private readonly object reservationLock = new object();

    public TimeSlotRepositoryMemory()
    {
        //Læser testdata fra Data/timeslots.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "timeslots.json"));
        timeSlots = JsonSerializer.Deserialize<List<TimeSlot>>(json) ?? new List<TimeSlot>();
    }

   /*----henter et specifikt mødetidspunkt ud fra dets id----*/
    public TimeSlot? GetTimeSlotById(string TimeSlotId)
    {
        return timeSlots.FirstOrDefault(t => t.TimeSlot_Id == TimeSlotId);
    }

    /*----Henter en sælgers ledige og fremtidige mødetidspunkter----*/
    public List<TimeSlot> GetAvailableTimeSlots(int salesPersonId)
    {
        lock (reservationLock)
        {
            return timeSlots.Where(t =>
                t.SalesPerson_Id == salesPersonId &&
                t.TimeSlotStatus == "Available" &&
                t.StartTime > DateTime.UtcNow).ToList();
        }
    }
    
    /*----Reserverer et mødetidspunkt, hvis det stadig er ledigt----*/
    public bool ReserveTimeSlot(string timeSlotId)
    {
        // Sikrer, at opslag, kontrol og reservation udføres uden at en anden forespørgsel kan reservere tidspunktet samtidig
        lock (reservationLock)
        {
            //Finder mødetidspunktet ud fra dets ID
            TimeSlot? timeSlot = timeSlots.FirstOrDefault(t => t.TimeSlot_Id == timeSlotId);

            //Returnerer false, hvis tidspunktet ikke findes, ikke er ledigt eller ligger i fortiden
            if (timeSlot == null || timeSlot.TimeSlotStatus != "Available" || timeSlot.StartTime <= DateTime.UtcNow)
            {
                return false;
            }

            //Ændrer tidspunktets status til Reserved
            timeSlot.TimeSlotStatus = "Reserved";

            //Returnerer true, fordi reservationen lykkedes
            return true;
        }
    }

    /*henter alle timeslots - også de ældre så man kan gå tilbage i kalenderen*/
    public List<TimeSlot> GetAllTimeSlotsBySalesPerson(int salesPersonId)
    {
        return timeSlots.Where(t => t.SalesPerson_Id == salesPersonId).ToList();
    }

    /*opretter et nyt timeslot*/
    public TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot)
    {
        lock (reservationLock) //Sikrer, at kun en ad gangen udfører denne kode
        
        {
            //Genererer et unikt ObjectId
            timeSlot.TimeSlot_Id = ObjectId.GenerateNewId().ToString();//Genererer et nyt, unikt ObjectId og konverterer det til en string
            
            //Tilføjer forespørgslen til listen
            timeSlots.Add(timeSlot);
            
            //returnere det nye timeslot objekt
            return timeSlot;
        }  
    }

    /*opdatere statussen på timeslottet*/
    public bool UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        TimeSlot? timeSlot = GetTimeSlotById(timeSlotId);

        if (timeSlot == null)
        {
            return false;
        }
        timeSlot.TimeSlotStatus = newStatus;

        return true;
    }

}