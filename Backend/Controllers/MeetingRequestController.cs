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


    /*Henter en mødeforespørgsel ud fra Id*/
    [HttpGet]
    public ActionResult<MeetingRequest> GetRequestById(string meetingRequestId)
    {
        // Henter mødeforespørgslen gennem repositoriet.
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        // Kontrollerer, om mødeforespørgslen eksisterer.
        if (meetingRequest == null)
        {
            return NotFound();
        }

        // Returnerer 200 OK sammen med mødeforespørgslen.
        return Ok(meetingRequest);
    }
    
    
    
    /* Opretter en ny mødeforespørgsel */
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

        // Kontrollerer, om kundens e-mail indeholder @ og punktum
        if (!meetingRequest.Customer.Email.Contains("@") || !meetingRequest.Customer.Email.Contains("."))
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

        // Forsøger at reservere mødetidspunktet gennem repositoriet
        bool reserved = timeSlotRepository.ReserveTimeSlot(meetingRequest.TimeSlot_Id);

        // Kontrollerer, om reservationen lykkedes
        if (!reserved)
        {
            return Conflict();
        }

        // Tilknytter mødeforespørgslen til den sælger, som ejer det valgte tidspunkt
        meetingRequest.SalesPerson_Id = timeSlot.SalesPerson_Id;

        // Initialiserer en tom liste over mailnotifikationer, da mødeforespørgslen endnu ikke er blevet behandlet
        meetingRequest.EmailNotifications = new List<EmailNotification>();
        
        // Gemmer mødeforespørgslen gennem repositoriet
        MeetingRequest createdRequest = meetingRequestRepository.Add(meetingRequest);

        // Returnerer 201 Created sammen med den oprettede mødeforespørgsel
        return StatusCode(201, createdRequest);
    }


    
    /*Henter alle mødeforespørgsler tilknyttet en bestemt sælger */
    [HttpGet("salesperson/{salesPersonId}")]
    public ActionResult<List<MeetingRequest>> GetMyRequests(string salesPersonId)
    {
        // Henter sælgerens mødeforespørgsler gennem repositoriet
        List<MeetingRequest> meetingRequests = meetingRequestRepository.GetMyRequests(salesPersonId);

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(meetingRequests);
    }

    

    /* Opdaterer statussen på en mødeforespørgsel ved godkendelse, afvisning eller annullering */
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

        // Henter mødetidspunktet og sælgeren, der er tilknyttet mødeforespørgslen
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

        // Kontrollerer, om begge objekter eksisterer
        if (timeSlot == null || salesPerson == null)
        {
            return NotFound();
        }

        // Deklarerer lokale variabler til mødetidspunktets forventede nuværende status og den nye status
        string currentStatus;
        string newStatus;


        // Ved godkendelse ændres mødetidspunktets status fra Reserved til Booked
        if (meetingRequest.RequestStatus == "Pending" && status == "Accepted")
        {
            currentStatus = "Reserved";
            newStatus = "Booked";
        }

        // Ved afvisning ændres mødetidspunktets status fra Reserved til Available
        else if (meetingRequest.RequestStatus == "Pending" && status == "Rejected")
        {
            currentStatus = "Reserved";
            newStatus = "Available";
        }

        // Ved annullering ændres mødetidspunktets status fra Booked til Available
        else if (meetingRequest.RequestStatus == "Accepted" && status == "Cancelled")
        {
            currentStatus = "Booked";
            newStatus = "Available";
        }

        // Returnerer 400 Bad Request, hvis statusændringen ikke er tilladt
        else
        {
            return BadRequest();
        }

        // Kontrollerer, om mødetidspunktets faktiske status matcher den forventede status
        if (timeSlot.TimeSlotStatus != currentStatus)
        {
            return Conflict();
        }

        // Opdaterer mødeforespørgslens status gennem repositoriet
        if (!meetingRequestRepository.UpdateStatus(meetingRequestId, status))
        {
            return Conflict();
        }

        // Opdaterer mødetidspunktets status gennem repositoriet
        if (!timeSlotRepository.UpdateStatus(meetingRequest.TimeSlot_Id, currentStatus, newStatus))
        {
            return StatusCode(500);
        }

        try
        {
            // Genererer mailnotifikationen og simulerer afsendelsen.
            EmailNotification notification = emailService.SendStatusNotification(
                meetingRequest, salesPerson, timeSlot, status);

            // Gemmer mailnotifikationen i mødeforespørgslens EmailNotifications-array.
            bool notificationSaved = meetingRequestRepository.AddEmailNotification(
                meetingRequestId, notification);

            // Kontrollerer, om mailnotifikationen blev gemt.
            if (!notificationSaved)
            {
                return Ok("Mødeforespørgslen er opdateret, men mailhistorikken kunne ikke gemmes.");
            }

            // Kontrollerer, om den simulerede mailafsendelse lykkedes.
            if (notification.Status != "Failed")
            {
                return Ok("Mødeforespørgslen er opdateret, og mailafsendelsen er simuleret.");
            }
        }
        catch (Exception ex)
        {
            // Logger fejl ved generering, afsendelse eller lagring af mailnotifikationen.
            Console.WriteLine($"Email notification error: {ex.Message}");

            return Ok("Mødeforespørgslen er opdateret, men håndteringen af mailnotifikationen mislykkedes.");
        }

        return Ok("Mødeforespørgslen er opdateret, men mailafsendelsen mislykkedes.");

    }
    
    
    
    /* Omarrangerer et accepteret møde */
    [HttpPut("reschedule/{meetingRequestId}")]
    public ActionResult RescheduleMeetingRequest(string meetingRequestId, string newTimeSlotId)
    {
        // Henter mødeforespørgslen ud fra dens Id
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        // Kontrollerer, om mødeforespørgslen eksisterer
        if (meetingRequest == null)
        {
            return NotFound();
        }

        // Kontrollerer, om mødeforespørgslen er accepteret,
        // da kun accepterede møder kan omarrangeres
        if (meetingRequest.RequestStatus != "Accepted")
        {
            return Conflict();
        }

        // Gemmer Id'et på det oprindelige mødetidspunkt
        string oldTimeSlotId = meetingRequest.TimeSlot_Id;

        // Henter det oprindelige og det nye mødetidspunkt gennem repositoriet
        TimeSlot? oldTimeSlot = timeSlotRepository.GetTimeSlotById(oldTimeSlotId);
        TimeSlot? newTimeSlot = timeSlotRepository.GetTimeSlotById(newTimeSlotId);

        // Henter sælgeren, der er tilknyttet mødeforespørgslen
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id!);

        // Kontrollerer, om begge mødetidspunkter og sælgeren eksisterer
        if (oldTimeSlot == null || newTimeSlot == null || salesPerson == null)
        {
            return NotFound();
        }

        // Kontrollerer, om det oprindelige mødetidspunkt er Booked,
        // og om det nye mødetidspunkt tilhører den samme sælger
        if (oldTimeSlot.TimeSlotStatus != "Booked" ||
            newTimeSlot.SalesPerson_Id != meetingRequest.SalesPerson_Id)
        {
            return Conflict();
        }

        // Forsøger at reservere det nye mødetidspunkt
        // ReserveTimeSlot kontrollerer allerede status og starttidspunkt
        if (!timeSlotRepository.ReserveTimeSlot(newTimeSlotId))
        {
            return Conflict();
        }

        // Ændrer det nye mødetidspunkts status fra Reserved til Booked
        if (!timeSlotRepository.UpdateStatus(newTimeSlotId, "Reserved", "Booked"))
        {
            // Forsøger at frigive det nye mødetidspunkt, hvis bookingen mislykkes
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Reserved", "Available");

            return Conflict();
        }

        // Opdaterer mødeforespørgslens reference til det nye mødetidspunkt
        if (!meetingRequestRepository.UpdateTimeSlot(meetingRequestId, newTimeSlotId))
        {
            // Forsøger at frigive det nye mødetidspunkt, hvis opdateringen mislykkes
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Booked", "Available");

            return Conflict();
        }

        // Frigiver det oprindelige mødetidspunkt ved at ændre statussen til Available
        if (!timeSlotRepository.UpdateStatus(oldTimeSlotId, "Booked", "Available"))
        {
            return StatusCode(500);
        }

        // Opdaterer de lokale objekter, så de indeholder de nye oplysninger
        // inden simuleringen af mailnotifikationen
        meetingRequest.TimeSlot_Id = newTimeSlotId;
        newTimeSlot.TimeSlotStatus = "Booked";

        try
        {
            // Genererer mailnotifikationen med det nye mødetidspunkt
            // og simulerer afsendelsen
            EmailNotification notification = emailService.SendStatusNotification(
                meetingRequest, salesPerson, newTimeSlot, "Rescheduled");

            // Gemmer mailnotifikationen i mødeforespørgslens EmailNotifications-array
            bool notificationSaved = meetingRequestRepository.AddEmailNotification(
                meetingRequestId, notification);

            // Kontrollerer, om mailnotifikationen blev gemt
            if (!notificationSaved)
            {
                return Ok("Mødetidspunktet er ændret, men mailhistorikken kunne ikke gemmes.");
            }

            // Kontrollerer, om den simulerede mailafsendelse lykkedes
            if (notification.Status != "Failed")
            {
                return Ok("Mødetidspunktet er ændret, og mailafsendelsen er simuleret.");
            }
        }
        catch (Exception ex)
        {
            // Logger fejl ved generering, afsendelse eller lagring af mailnotifikationen
            Console.WriteLine($"Email notification error: {ex.Message}");

            return Ok("Mødetidspunktet er ændret, men håndteringen af mailnotifikationen mislykkedes.");
        }

        // Mødetidspunktet er ændret, selvom mailafsendelsen mislykkedes
        return Ok("Mødetidspunktet er ændret, men mailafsendelsen mislykkedes.");
    }




    /* Afslutter en mødeforespørgsel og gemmer sælgerens notat */
    [HttpPut("complete/{meetingRequestId}")]
    public ActionResult CompleteMeetingRequest(string meetingRequestId, string? note, string salesPersonId)
    {
        // Henter mødeforespørgslen ud fra dens Id
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        //Kontrollerer, om mødeforespørgslen eksisterer
        if (meetingRequest == null)
        {
            return NotFound();
        }

        //Henter mødetidspunktet, der er tilknyttet mødeforespørgslen
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        // Kontrollere om mødetidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound();
        }

        //Validerer de tre forretningsregler:
        // 1. Mødeforespørgslen skal have statussen Accepted
        // 2. Mødetidspunktets starttidspunkt skal være overskredet
        // 3. Mødeforespørgslens sælger-Id skal matche det modtagne sælger-Id
        if (meetingRequest.RequestStatus != "Accepted" ||
            timeSlot.StartTime >= DateTime.UtcNow ||
            meetingRequest.SalesPerson_Id != salesPersonId)
        {
            return Conflict();
        }

        //Afslutter mødeforespørgslen og gemmer notatet gennem repositoriet
        bool completed = meetingRequestRepository.CompleteMeetingRequest(meetingRequestId, note);

        //Kontrollerer, om afslutningen lykkedes
        if (!completed)
        {
            return Conflict();
        }

        //Returnerer 200 OK, da mødeforespørgslen er afsluttet
        return Ok();
    }
}