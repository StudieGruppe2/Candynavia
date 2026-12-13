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
            return NotFound("The request does not exist");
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
            return NotFound("Meeting request not found");
        }

        // Henter mødetidspunktet og sælgeren, der er tilknyttet mødeforespørgslen
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

        // Kontrollerer, om begge objekter eksisterer
        if (timeSlot == null || salesPerson == null)
        {
            return NotFound("Time slot or salesperson not found");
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
            return BadRequest("Invalid status change");
        }

        // Kontrollerer, om mødetidspunktets faktiske status matcher den forventede status
        if (timeSlot.TimeSlotStatus != currentStatus)
        {
            return Conflict("Invalid time slot status");
        }

        // Opdaterer mødeforespørgslens status gennem repositoriet
        if (!meetingRequestRepository.UpdateStatus(meetingRequestId, status))
        {
            return Conflict("Meeting request could not be updated");
        }

        // Opdaterer mødetidspunktets status gennem repositoriet
        if (!timeSlotRepository.UpdateStatus(meetingRequest.TimeSlot_Id, currentStatus, newStatus))
        {
            return StatusCode(500, "Meeting request updated, but time slot update failed");
        }

        // Forsøger at simulere afsendelsen af en mailnotifikation til kunden
        try
        {
            EmailNotification notification = emailService.SendStatusNotification(meetingRequest, salesPerson, timeSlot, status);

            // Kontrollerer, om mailafsendelsen mislykkedes
            if (notification.Status == "Failed")
            {
                return Ok("Mødeforespørgslen er opdateret, men mailafsendelsen mislykkedes.");
            }
        }
        catch (Exception ex)
        {
            // Udskriver fejlen i backendens terminal
            Console.WriteLine($"Email error: {ex.Message}");

            // Returnerer 200 OK, da statusændringerne er gennemført selvom mailafsendelsen mislykkedes.
            return Ok("Mødeforespørgslen er opdateret, men mailafsendelsen mislykkedes.");
        }

        // Returnerer 200 OK, da statusændringerne og mailafsendelsen er gennemført
        return Ok("Mødeforespørgslen er opdateret, og mailafsendelsen er simuleret.");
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
            return NotFound("The meeting request does not exist");
        }

        // Kontrollerer, om mødeforespørgslen er accepteret, da kun accepterede møder kan omarrangeres
        if (meetingRequest.RequestStatus != "Accepted")
        {
            return Conflict("Only accepted meetings can be rescheduled");
        }

        // Gemmer Id'et på det oprindelige mødetidspunkt.
        string oldTimeSlotId = meetingRequest.TimeSlot_Id;

        // Henter det oprindelige og det nye mødetidspunkt gennem repositoriet
        TimeSlot? oldTimeSlot = timeSlotRepository.GetTimeSlotById(oldTimeSlotId);
        TimeSlot? newTimeSlot = timeSlotRepository.GetTimeSlotById(newTimeSlotId);

        // Kontrollerer, om begge mødetidspunkter eksisterer.
        if (oldTimeSlot == null || newTimeSlot == null)
        {
            return NotFound("Time slot does not exist");
        }

        // Kontrollerer, om det oprindelige mødetidspunkt er Booked, og om det nye mødetidspunkt tilhører den samme sælger.
        if (oldTimeSlot.TimeSlotStatus != "Booked" ||
            newTimeSlot.SalesPerson_Id != meetingRequest.SalesPerson_Id)
        {
            return Conflict("Invalid time slot");
        }

        //Forsøger at reservere det nye mødetidspunkt - ReserveTimeSlot kontrollerer allerede status og starttidspunkt
        if (!timeSlotRepository.ReserveTimeSlot(newTimeSlotId))
        {
            return Conflict("The new time slot is not available");
        }

        //Ændrer det nye mødetidspunkts status fra Reserved til Booked
        if (!timeSlotRepository.UpdateStatus(newTimeSlotId, "Reserved", "Booked"))
        {
            //Forsøger at frigive det nye mødetidspunkt, hvis bookingen mislykkes.
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Reserved", "Available");

            return Conflict("The new time slot could not be booked");
        }

        // Opdaterer mødeforespørgslens reference til det nye mødetidspunkt.
        if (!meetingRequestRepository.UpdateTimeSlot(meetingRequestId, newTimeSlotId))
        {
            //Forsøger at frigive det nye mødetidspunkt, hvis opdateringen mislykkes
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Booked", "Available");

            return Conflict("The meeting could not be rescheduled");
        }

        // Frigiver det oprindelige mødetidspunkt ved at ændre statussen til Available
        if (!timeSlotRepository.UpdateStatus(oldTimeSlotId, "Booked", "Available"))
        {
            return StatusCode(500, "The original time slot could not be released");
        }

        // Opdaterer de lokale objekter, så de indeholder de nye oplysninger inden simuleringen af mailnotifikationen.
        meetingRequest.TimeSlot_Id = newTimeSlotId;
        newTimeSlot.TimeSlotStatus = "Booked";

        // Forsøger at simulere afsendelsen af en mailnotifikation til kunden
        try
        {
            //Henter sælgeren, der er tilknyttet mødeforespørgslen
            SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

            //Kontrollerer, om sælgeren eksisterer
            if (salesPerson == null)
            {
                return Ok("Mødet er blevet flyttet, men mailafsendelsen mislykkedes.");
            }

            //Simulerer en mailnotifikation med oplysninger om det nye mødetidspunkt
            EmailNotification notification = emailService.SendStatusNotification(meetingRequest, salesPerson, newTimeSlot, "Rescheduled");

            //Kontrollerer, om mailafsendelsen mislykkedes
            if (notification.Status == "Failed")
            {
                return Ok("Mødet er blevet flyttet, men mailafsendelsen mislykkedes.");
            }
        }
        catch (Exception ex)
        {
            //Udskriver fejlen i backendens terminal
            Console.WriteLine($"Email error: {ex.Message}");

            //Returnerer 200 OK, da mødet er omarrangeret, selvom mailafsendelsen mislykkedes.
            return Ok("Mødet er blevet flyttet, men mailafsendelsen mislykkedes.");
        }

        // Returnerer 200 OK, da mødet er omarrangeret, og mailafsendelsen er simuleret.
        return Ok("Mødet er blevet flyttet, og mailafsendelsen er simuleret.");
    }

    

    /* Afslutter en mødeforespørgsel og gemmer sælgerens notat */
    [HttpPut("complete/{meetingRequestId}")]
    public ActionResult<bool> CompleteMeetingRequest(string meetingRequestId, string? note, string salesPersonId)
    {
        // Henter mødeforespørgslen ud fra dens Id
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        //Kontrollerer, om mødeforespørgslen eksisterer
        if (meetingRequest == null)
        {
            return NotFound("Meeting request does not exist");
        }

        //Henter mødetidspunktet, der er tilknyttet mødeforespørgslen
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        // Kontrollere om mødetidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound("Time slot does not exist");
        }

        //Validerer de tre forretningsregler:
        // 1. Mødeforespørgslen skal have statussen Accepted
        // 2. Mødetidspunktets starttidspunkt skal være overskredet
        // 3. Mødeforespørgslens sælger-Id skal matche det modtagne sælger-Id
        if (meetingRequest.RequestStatus != "Accepted" ||
            timeSlot.StartTime >= DateTime.UtcNow ||
            meetingRequest.SalesPerson_Id != salesPersonId)
        {
            return Conflict("Meeting request cannot be completed");
        }

        //Afslutter mødeforespørgslen og gemmer notatet gennem repositoriet
        bool completed = meetingRequestRepository.CompleteMeetingRequest(meetingRequestId, note);

        //Kontrollerer, om afslutningen lykkedes
        if (!completed)
        {
            return Conflict("Meeting request could not be completed");
        }

        //Returnerer 200 OK sammen med resultatet af afslutningen
        return Ok(completed);
    }
}