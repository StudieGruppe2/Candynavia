using System.Text.Json;
using Core;
using MongoDB.Bson;

namespace Backend.Repositories;

public class TimeSlotRepositoryMemory : ITimeSlotRepository
{
    // Gemmer mødetidspunkterne i hukommelsen i stedet for i en database
    private readonly List<TimeSlot> timeSlots;

    //Lock-objekt der beskytter adgangen til listen ved samtidige forespørgsler
    private readonly object lockObject = new object();


    /*Initialisering af repositoriet og indlæsning af testdata*/
    // Constructoren køres, når repositoriet bliver oprettet
    public TimeSlotRepositoryMemory()
    {
        //Læser testdata fra Data/timeslots.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "timeslots.json"));

        // Omdanner JSON-data til en liste af TimeSlot-objekter - Hvis resultatet er null, oprettes en tom liste
        timeSlots = JsonSerializer.Deserialize<List<TimeSlot>>(json) ?? new List<TimeSlot>();
    }


    /*Henter et specifikt mødetidspunkt ud fra Id*/
    public TimeSlot? GetTimeSlotById(string timeSlotId)
    {
        lock (lockObject)
        {
            //Returnerer det første objekt, hvor TimeSlot_Id matcher det modtagne Id eller null, hvis objektet ikke findes
            return timeSlots.FirstOrDefault(t => t.TimeSlot_Id == timeSlotId);
        }
    }


    /*Henter en sælgers ledige og fremtidige mødetidspunkter */
    public List<TimeSlot> GetAvailableTimeSlots(string salesPersonId)
    {
        lock (lockObject)
        {
            // Finder alle objekter, der opfylder følgende tre betingelser:
            // 1. SalesPerson_Id matcher det modtagne sælger-Id
            // 2. Mødetidspunktet har statussen Available
            // 3. Starttidspunktet ligger i fremtiden
            // Returnerer objekterne som en liste, som kan være tom
            return timeSlots.Where(t =>
                t.SalesPerson_Id == salesPersonId &&
                t.TimeSlotStatus == "Available" &&
                t.StartTime > DateTime.UtcNow).ToList();
        }
    }


    /*Reserverer et mødetidspunkt, hvis det stadig er ledigt*/
    public bool ReserveTimeSlot(string timeSlotId)
    {
        //Sikrer at opslag, kontrol og reservation sker inden for samme lock
        lock (lockObject)
        {
            // Henter mødetidspunktet ud fra Id
            TimeSlot? timeSlot = GetTimeSlotById(timeSlotId);

            // Kontrollerer, om følgende tre betingelser er opfyldt:
            // 1. Mødetidspunktet eksisterer
            // 2. Mødetidspunktet har statussen Available
            // 3. Starttidspunktet ligger i fremtiden
            if (timeSlot == null ||
                timeSlot.TimeSlotStatus != "Available" ||
                timeSlot.StartTime <= DateTime.UtcNow)
            {
                return false;
            }

            // Ændrer TimeSlotStatus til Reserved
            timeSlot.TimeSlotStatus = "Reserved";

            // Returnerer true, da mødetidspunktet blev reserveret
            return true;
        }
    }


    /*Henter alle mødetidspunkter tilknyttet en bestemt sælger */
    public List<TimeSlot> GetAllTimeSlotsBySalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            //Finder alle objekter, hvor SalesPerson_Id matcher det modtagne Id og returnerer dem som en liste, som kan være tom
            //Tidligere mødetidspunkter medtages også, så sælgeren kan se tilbage i kalenderen
            return timeSlots.Where(t => t.SalesPerson_Id == salesPersonId).ToList();
        }
    }


    /* Opretter et nyt mødetidspunkt */
    public TimeSlot? CreateNewTimeSlot(TimeSlot timeSlot)
    {
        // Sikrer at overlapkontrol og oprettelse sker inden for samme lock
        lock (lockObject)
        {
            //Undersøger, om sælgeren allerede har et mødetidspunkt, der overlapper det ønskede tidsrum.
            // Alle tre betingelser skal være opfyldt:
            // 1. Mødetidspunkterne tilhører samme sælger
            // 2. Det eksisterende starttidspunkt ligger før det nye sluttidspunkt
            // 3. Det eksisterende sluttidspunkt ligger efter det nye starttidspunkt
            // Any() returnerer true, hvis mindst ét objekt matcher betingelserne
            bool overlaps = timeSlots.Any(t =>
                t.SalesPerson_Id == timeSlot.SalesPerson_Id &&
                t.StartTime < timeSlot.EndTime &&
                t.EndTime > timeSlot.StartTime);

            // Returnerer null, hvis det nye mødetidspunkt overlapper et eksisterende tidspunkt
            if (overlaps)
            {
                return null;
            }

            // Genererer et nyt ObjectId og konverterer det til en string, så et eventuelt Id fra frontend ikke anvendes
            timeSlot.TimeSlot_Id = ObjectId.GenerateNewId().ToString();

            // Tilføjer objektet til listen i hukommelsen
            timeSlots.Add(timeSlot);

            // Returnerer det oprettede objekt
            return timeSlot;
        }
    }


    /* Opdaterer statussen på et eksisterende mødetidspunkt */
    public bool UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        lock (lockObject)
        {
            // Henter mødetidspunktet ud fra ID.
            TimeSlot? timeSlot = GetTimeSlotById(timeSlotId);

            // Kontrollerer, om mødetidspunktet eksisterer,
            // og om TimeSlotStatus matcher den forventede nuværende status.
            if (timeSlot == null || timeSlot.TimeSlotStatus != currentStatus)
            {
                return false;
            }

            // Returnerer false, hvis den nye status er identisk
            // med den nuværende status, da objektet ikke ændres.
            if (currentStatus == newStatus)
            {
                return false;
            }

            // Ændrer TimeSlotStatus til den modtagne nye status.
            timeSlot.TimeSlotStatus = newStatus;

            // Returnerer true, da mødetidspunktets status blev ændret.
            return true;
        }
    }
    
    
    
    /* Sletter alle mødetidspunkter tilknyttet en bestemt sælger */
    public void DeleteTimeSlotsBySalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            // Fjerner alle mødetidspunkter, hvor SalesPerson_Id matcher det modtagne Id
            timeSlots.RemoveAll(t => t.SalesPerson_Id == salesPersonId);
        }
    }
}