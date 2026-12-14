using Backend.Repositories;
using Backend.Services;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class MeetingRequestController : ControllerBase
{
    // Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser.
    // Dette følger Dependency Inversion-princippet og gør det muligt at skifte mellem Memory- og MongoDB-implementeringer uden at ændre controlleren.
    private readonly IMeetingRequestRepository meetingRequestRepository;
    private readonly ITimeSlotRepository timeSlotRepository;
    private readonly ISalesPersonRepository salesPersonRepository;

    // Service til simulering af mailnotifikationer til kunden.
    private readonly EmailService emailService;


    // Dependency Injection gennem constructoren. Controlleren modtager de afhængigheder, der er registreret i Program.cs.
    public MeetingRequestController(IMeetingRequestRepository meetingRequestRepository, ITimeSlotRepository timeSlotRepository, ISalesPersonRepository salesPersonRepository, EmailService emailService)
    {
        // Gemmer de modtagne referencer i instansvariablerne,
        // så de kan anvendes i controllerens metoder.
        this.meetingRequestRepository = meetingRequestRepository;
        this.timeSlotRepository = timeSlotRepository;
        this.salesPersonRepository = salesPersonRepository;
        this.emailService = emailService;
    }


    
    /* Opretter en ny mødeforespørgsel */
    // Bruges i RequestWindow, når kunden indsender en mødeforespørgsel.
    [HttpPost]
    public ActionResult<MeetingRequest> CreateRequest(MeetingRequest meetingRequest)
    {
        // Kontrollerer, om kunden har angivet et formål med mødet og givet samtykke
        if (string.IsNullOrWhiteSpace(meetingRequest.Description) || !meetingRequest.Consent)
        {
            return BadRequest();
        }

        // Kontrollerer, om Customer-objektet eksisterer
        if (meetingRequest.Customer == null)
        {
            return BadRequest();
        }

        // Kontrollerer, om alle påkrævede kundeoplysninger er udfyldt
        if (string.IsNullOrWhiteSpace(meetingRequest.Customer.Name) ||
            string.IsNullOrWhiteSpace(meetingRequest.Customer.Email) ||
            string.IsNullOrWhiteSpace(meetingRequest.Customer.Phone) ||
            string.IsNullOrWhiteSpace(meetingRequest.Customer.Company) ||
            string.IsNullOrWhiteSpace(meetingRequest.Customer.Position) ||
            string.IsNullOrWhiteSpace(meetingRequest.Customer.PostalCode))
        {
            return BadRequest();
        }

        // Kontrollerer, at postnummeret består af fire cifre
        if (meetingRequest.Customer.PostalCode.Length != 4)
        {
            return BadRequest();
        }
        
        // Tildeler mødeforespørgslen det aktuelle oprettelsestidspunkt i UTC
        meetingRequest.CreatedAt = DateTime.UtcNow;

        // Tildeler statussen Pending, da sælgeren endnu ikke har behandlet forespørgslen
        meetingRequest.RequestStatus = "Pending";
 

        // Henter det valgte mødetidspunkt gennem repositoriet
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        // Kontrollerer, om mødetidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound();
        }

        //Forsøger at reservere mødetidspunktet gennem repositoriet
        bool reserved = timeSlotRepository.ReserveTimeSlot(meetingRequest.TimeSlot_Id);

        // Kontrollerer, om reservationen lykkedes
        if (!reserved)
        {
            return Conflict();
        }

        //Tilknytter mødeforespørgslen til den sælger, som ejer det valgte tidspunkt
        meetingRequest.SalesPerson_Id = timeSlot.SalesPerson_Id;

        //Initialiserer et tomt sælgernotat og en tom mailhistorik
        meetingRequest.Note = "";
        meetingRequest.EmailNotifications = new List<EmailNotification>();
        
        //Gemmer mødeforespørgslen gennem repositoriet
        MeetingRequest createdRequest = meetingRequestRepository.Add(meetingRequest);

        //Returnerer 201 Created sammen med den oprettede mødeforespørgsel
        return StatusCode(201, createdRequest);
    }


    
    /*Henter alle mødeforespørgsler tilknyttet en bestemt sælger*/
    // Bruges i MyMeetingRequestsPage til at indlæse og opdatere sælgerens mødeforespørgsler.
    [HttpGet("salesperson/{salesPersonId}")]
    public ActionResult<List<MeetingRequest>> GetMyRequests(string salesPersonId)
    {
        // Henter sælgerens mødeforespørgsler gennem repositoriet
        List<MeetingRequest> meetingRequests = meetingRequestRepository.GetMyRequests(salesPersonId);

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(meetingRequests);
    }

    

    /* Opdaterer statussen på en mødeforespørgsel */
    // Bruges i MyMeetingRequestsPage, når sælgeren accepterer, afviser eller annullerer en mødeforespørgsel
    [HttpPut("status/{meetingRequestId}")]
    public ActionResult UpdateStatus(string meetingRequestId, string status)
    {
        // Henter mødeforespørgslen ud fra dens Id
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        // Kontrollerer, om mødeforespørgslen eksisterer
        if (meetingRequest == null)
        {
            return NotFound();
        }

        // Kontrollerer, om mødeforespørgslen har en tilknyttet sælger
        if (string.IsNullOrWhiteSpace(meetingRequest.SalesPerson_Id))
        {
            return Conflict();
        }

        // Henter det tilknyttede mødetidspunkt og sælgeren
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

        // Kontrollerer, om begge objekter eksisterer
        if (timeSlot == null || salesPerson == null)
        {
            return NotFound();
        }

        // Variabler til mødetidspunktets forventede og nye status
        string currentStatus;
        string newStatus;

        // Ved accept eller afvisning skal mødeforespørgslen have statussen Pending
        if (meetingRequest.RequestStatus == "Pending" && (status == "Accepted" || status == "Rejected"))
        {
            currentStatus = "Reserved";

            // Booker tidspunktet ved accept og frigiver det ved afvisning
            newStatus = status == "Accepted" ? "Booked" : "Available";
        }

        // Ved annullering frigives det bookede mødetidspunkt
        else if (meetingRequest.RequestStatus == "Accepted" && status == "Cancelled")
        {
            currentStatus = "Booked";
            newStatus = "Available";
        }

        // Afviser ugyldige statusændringer
        else
        {
            return BadRequest();
        }

        // Opdaterer kun mødetidspunktets status, hvis den nuværende status matcher currentStatus
        if (!timeSlotRepository.UpdateStatus(meetingRequest.TimeSlot_Id, currentStatus, newStatus))
        {
            return Conflict();
        }

        // Forsøger at opdatere mødeforespørgslens status gennem repositoriet
        if (!meetingRequestRepository.UpdateStatus(meetingRequestId, status))
        {
            // Hvis opdateringen mislykkes, forsøges mødetidspunktets oprindelige status gendannet ved at bytte om på newStatus og currentStatus
            timeSlotRepository.UpdateStatus(meetingRequest.TimeSlot_Id, newStatus, currentStatus);

            // Returnerer 500 Internal Server Error, da den samlede statusændring mislykkedes
            return StatusCode(500);
        }

        // Simulerer og gemmer mailnotifikationen gennem hjælpemetoden
        if (!SendAndSaveNotification(meetingRequest, salesPerson, timeSlot, status))
        {
            return Ok("Mødeforespørgslen er opdateret, men mailhåndteringen mislykkedes.");
        }

        // Returnerer 200 OK - beskeden vises for sælgeren i MyMeetingRequestsPage
        return Ok("Mødeforespørgslen er opdateret, og mailafsendelsen er simuleret.");
    }
    
    
    
    /* Omarrangerer et accepteret møde */
    // Bruges i MeetingRequestInfoWindow, når sælgeren ændrer et mødetidspunkt.
    [HttpPut("reschedule/{meetingRequestId}")]
    public ActionResult RescheduleMeetingRequest(string meetingRequestId, string newTimeSlotId)
    {
        // Henter mødeforespørgslen gennem repositoriet
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        if (meetingRequest == null)
        {
            return NotFound();
        }

        // Kontrollerer, om mødeforespørgslen er accepteret og har en tilknyttet sælger
        if (meetingRequest.RequestStatus != "Accepted" || string.IsNullOrWhiteSpace(meetingRequest.SalesPerson_Id))
        {
            return Conflict();
        }

        // Gemmer det oprindelige mødetidspunkts Id
        string oldTimeSlotId = meetingRequest.TimeSlot_Id;

        // Henter begge mødetidspunkter og sælgeren
        TimeSlot? oldTimeSlot = timeSlotRepository.GetTimeSlotById(oldTimeSlotId);
        TimeSlot? newTimeSlot = timeSlotRepository.GetTimeSlotById(newTimeSlotId);
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

        // Kontrollerer, om alle tre objekter eksisterer
        if (oldTimeSlot == null || newTimeSlot == null || salesPerson == null)
        {
            return NotFound();
        }

        // Kontrollerer mødetidspunkterne og sikrer, at det nye tidspunkt tilhører samme sælger
        if (oldTimeSlot.TimeSlotStatus != "Booked" ||
            oldTimeSlot.StartTime <= DateTime.UtcNow ||
            newTimeSlot.StartTime <= DateTime.UtcNow ||
            newTimeSlot.SalesPerson_Id != meetingRequest.SalesPerson_Id)
        {
            return Conflict();
        }

        // Forsøger at booke det nye mødetidspunkt direkte
        if (!timeSlotRepository.UpdateStatus(newTimeSlotId, "Available", "Booked"))
        {
            return Conflict();
        }

        // Forsøger at tilknytte mødeforespørgslen til det nye mødetidspunkt
        if (!meetingRequestRepository.UpdateTimeSlot(meetingRequestId, newTimeSlotId))
        {
            // Forsøger at frigive det nye tidspunkt, hvis tilknytningen mislykkes
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Booked", "Available");
            return Conflict();
        }

        // Forsøger at frigive det oprindelige mødetidspunkt
        if (!timeSlotRepository.UpdateStatus(oldTimeSlotId, "Booked", "Available"))
        {
            return StatusCode(500);
        }

        // Opdaterer de hentede objekter inden mailhåndteringen
        meetingRequest.TimeSlot_Id = newTimeSlotId;
        newTimeSlot.TimeSlotStatus = "Booked";

        // Simulerer og gemmer mailnotifikationen gennem hjælpemetoden
        if (!SendAndSaveNotification(meetingRequest, salesPerson, newTimeSlot, "Rescheduled"))
        {
            return Ok("Mødetidspunktet er ændret, men mailhåndteringen mislykkedes.");
        }

        return Ok("Mødetidspunktet er ændret, og mailafsendelsen er simuleret.");
    }
    
    
    
    /*Afslutter en mødeforespørgsel og gemmer sælgerens notat*/
    //Bruges i MeetingRequestInfoWindow, når sælgeren afslutter et afholdt møde.
    [HttpPut("complete/{meetingRequestId}")]
    public ActionResult CompleteMeetingRequest(string meetingRequestId, string? note, string salesPersonId)
    {
        // Henter mødeforespørgslen ud fra dens Id
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        // Kontrollerer, om mødeforespørgslen eksisterer
        if (meetingRequest == null)
        {
            return NotFound();
        }

        // Henter det tilknyttede mødetidspunkt
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        // Kontrollerer, om mødetidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound();
        }

        //Kontrollerer om mødet er accepteret, sluttidspunktet er nået, og mødeforespørgslen tilhører den angivne sælger
        if (meetingRequest.RequestStatus != "Accepted" || timeSlot.EndTime > DateTime.UtcNow || meetingRequest.SalesPerson_Id != salesPersonId)
        {
            return Conflict();
        }

        //Afslutter mødeforespørgslen og gemmer notatet gennem repositoriet
        bool completed = meetingRequestRepository.CompleteMeetingRequest(meetingRequestId, note);

        //Kontrollere om afslutningen lykkedes
        if (!completed)
        {
            return Conflict();
        }

        //Returnerer 200 OK, da mødeforespørgslen er afsluttet
        return Ok();
    }
    
    
    
    /* Simulerer og gemmer en mailnotifikation */
    //Genbruges i UpdateStatus og RescheduleMeetingRequest
    private bool SendAndSaveNotification(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot, string notificationType)
    {
        try
        {
            // Genererer mailnotifikationen og simulerer afsendelsen
            EmailNotification notification = emailService.SendStatusNotification(meetingRequest, salesPerson, timeSlot, notificationType);

            // Gemmer mailnotifikationen i mødeforespørgslens mailhistorik
            bool notificationSaved = meetingRequestRepository.AddEmailNotification(meetingRequest.MeetingRequest_Id!, notification);

            // Returnerer true, hvis mailsimuleringen og lagringen lykkedes
            return notificationSaved && notification.Status == "Sent";
        }
        catch
        {
            //Returnerer false hvis der opstår en fejl under mailhåndteringen
            return false;
        }
    }
}