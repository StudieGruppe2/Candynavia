using System.Text.Json;
using Core;
using MongoDB.Bson; //giver adgang til vores Object_Id

namespace Backend.Repositories;

public class MeetingRequestRepositoryMemory : IMeetingRequestRepository
{
    //Listen gemmer forespørgslerne i hukommelsen i stedet for en database
    private readonly List<MeetingRequest> meetingRequests;

    //Lock-objekt, der beskytter adgangen til listen ved samtidige forespørgsler
    private readonly object lockObject = new object();

    /*Initialisering af repositoriet og indlæsning af testdata*/
    public MeetingRequestRepositoryMemory()
    {
        //Læser testdata fra Data/meetingrequests.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "meetingrequests.json"));

        // Omdanner JSON-data til en liste af MeetingRequest-objekter - hvis resultatet er null, oprettes en tom liste.
        meetingRequests = JsonSerializer.Deserialize<List<MeetingRequest>>(json) ?? new List<MeetingRequest>();
    }




    /*Henter en mødeforespørgsel ud fra Id*/
    public MeetingRequest? GetById(string meetingRequestId)
    {
        lock (lockObject)
        {
            //returnerer det første objekt hvor MeetingRequest_Id matcher det modtagne Id, eller null hvis objektet ikke findes
            return meetingRequests.FirstOrDefault(m => m.MeetingRequest_Id == meetingRequestId);
        }
    }



    /* Opretter en ny mødeforespørgsel */
    public MeetingRequest Add(MeetingRequest meetingRequest)
    {
        lock (lockObject)
        {
            //Genererer et nyt ObjectId og konverterer det til en string, så et eventuelt Id fra frontend ikke anvendes
            meetingRequest.MeetingRequest_Id = ObjectId.GenerateNewId().ToString();

            //Tilføjer objektet til listen i hukommelsen
            meetingRequests.Add(meetingRequest);

            //Returnerer det oprettede objekt
            return meetingRequest;
        }
    }



    /* Henter alle mødeforespørgsler tilknyttet en bestemt sælger */
    public List<MeetingRequest> GetMyRequests(string salesPersonId)
    {
        lock (lockObject)
        {
            //Finder alle objekter hvor SalesPerson_Id matcher det modtagne Id og returnerer dem som en liste som kan være tom
            return meetingRequests.Where(m => m.SalesPerson_Id == salesPersonId).ToList();
        }
    }



    /* Opdaterer statussen på en mødeforespørgsel */
    public bool UpdateStatus(string meetingRequestId, string requestStatus)
    {
        lock (lockObject)
        {
            //Henter mødeforespørgslen ud fra Id
            MeetingRequest? meetingRequest = GetById(meetingRequestId);

            //Kontrollerer om mødeforespørgslen eksisterer
            if (meetingRequest == null)
            {
                return false;
            }

            //Ændrer RequestStatus til den modtagne status
            meetingRequest.RequestStatus = requestStatus;

            //Returnerer true, da mødeforespørgslen blev fundet og opdateringen udført
            return true;
        }
    }



    /* Opdaterer mødeforespørgslens reference til et nyt mødetidspunkt */
    public bool UpdateTimeSlot(string meetingRequestId, string newTimeSlotId)
    {
        lock (lockObject)
        {
            //Henter mødeforespørgslen ud fra Id
            MeetingRequest? meetingRequest = GetById(meetingRequestId);

            //Kontrollerer om mødeforespørgslen eksisterer
            if (meetingRequest == null)
            {
                return false;
            }

            //Ændrer TimeSlot_Id til det nye mødetidspunkts Id
            meetingRequest.TimeSlot_Id = newTimeSlotId;

            //Returnerer true, da mødeforespørgslen blev fundet og opdateringen udført
            return true;
        }
    }
    
    
    
    /* Tilføjer en mailnotifikation til en mødeforespørgsel */
    public bool AddEmailNotification(string meetingRequestId, EmailNotification notification)
    {
        lock (lockObject)
        {
            // Henter mødeforespørgslen ud fra Id
            MeetingRequest? meetingRequest = GetById(meetingRequestId);

            // Kontrollerer, om mødeforespørgslen eksisterer
            if (meetingRequest == null)
            {
                return false;
            }

            // Tilføjer mailnotifikationen til mødeforespørgslens liste
            meetingRequest.EmailNotifications.Add(notification);

            // Returnerer true, da mailnotifikationen er tilføjet
            return true;
        }
    }
    
    

    /* Afslutter en mødeforespørgsel og gemmer sælgerens notat */
    public bool CompleteMeetingRequest(string meetingRequestId, string? note)
    {
        lock (lockObject)
        {
            //Henter mødeforespørgslen ud fra Id
            MeetingRequest? meetingRequest = GetById(meetingRequestId);

            //Kontrollerer om mødeforespørgslen eksisterer
            if (meetingRequest == null)
            {
                return false;
            }

            //Ændrer RequestStatus til Completed og gemmer sælgerens notat
            //Begge felter opdateres inden for det samme lock
            meetingRequest.RequestStatus = "Completed";
            meetingRequest.Note = note ?? ""; // Gemmer en tom string, hvis note er null

            //Returnerer true, da mødeforespørgslen blev fundet og opdateringen udført
            return true;
        }
    }
    
    
    
    /* Sletter alle mødeforespørgsler tilknyttet en bestemt sælger */
    public void DeleteMeetingRequestsBySalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            // Fjerner alle mødeforespørgsler, hvor SalesPerson_Id matcher det modtagne Id
            meetingRequests.RemoveAll(m => m.SalesPerson_Id == salesPersonId);
        }
    }
}