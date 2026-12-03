using Backend.Repositories;
using Backend.Services; //Giver adgang til repository-interfaces
using Core; //Giver adgang til de fælles modelklasser
using Microsoft.AspNetCore.Mvc; //Giver adgang til controllerklasser, attributter og HTTP-resultater.

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")] //Anvender controllerens navn uden endelsen "controller" som route - så routen bliver "MeetingRequest"

public class MeetingRequestController : ControllerBase //Klassen nedarver funktionalitet fra ControllerBase
{
    //Controlleren bruger interfacet i stedet for et bestemt repository
    //Det kaldes Dependency Inversion og gør det muligt at skifte mellem Memory og MongoDB
    private readonly IMeetingRequestRepository meetingRequestRepository;
    private readonly ITimeSlotRepository timeSlotRepository;
    private readonly ISalesPersonRepository salesPersonRepository;
    private readonly EmailService emailService;

    //Dependency Injection gennem constructoren
    public MeetingRequestController(IMeetingRequestRepository meetingRequestRepository, ITimeSlotRepository timeSlotRepository,  ISalesPersonRepository salesPersonRepository,  EmailService emailService)
    {
        this.meetingRequestRepository = meetingRequestRepository;
        this.timeSlotRepository = timeSlotRepository;
        this.salesPersonRepository = salesPersonRepository;
        this .emailService = emailService;
    }


    /*Hent mødeforespørgelser*/
    [HttpGet]
    public ActionResult<MeetingRequest> GetRequestById(string meetingRequestId)
    {
        //Leder efter forespørgslen i repository
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        //Hvis forespørgslen ikke findes, returneres 404 Not Found
        if (meetingRequest == null)
        {
            return NotFound("The request does not exist");
        }

        //Returnerer forespørgslen til frontend
        return meetingRequest;
    }


    /*Lav ny mødeforespørgsel*/
    //den der rammes når brugeren trykker på send mødeforspørgsel
    [HttpPost]
    public ActionResult<MeetingRequest> CreateRequest(MeetingRequest meetingRequest)
    {
        //Validerer mødeforespørgslen
        if (string.IsNullOrWhiteSpace(meetingRequest.Description) //IsNullOrWhiteSpace bruges til at tjekke om der blot er skrevet et mellemrum
            || meetingRequest.Consent == false)
        {
            return BadRequest("You must enter a description and give consent");
        }

        //Kontrollerer, at Customer-objektet eksisterer
        if (meetingRequest.Customer == null)
        {
            return BadRequest("Customer information is required");
        }
        
        // Validerer kundens oplysninger
        if (string.IsNullOrWhiteSpace(meetingRequest.Customer.Name) //IsNullOrWhiteSpace bruges til at tjekke om der blot er skrevet et mellemrum
            || string.IsNullOrWhiteSpace(meetingRequest.Customer.Email)
            || string.IsNullOrWhiteSpace(meetingRequest.Customer.Phone)
            || string.IsNullOrWhiteSpace(meetingRequest.Customer.Company)
            || string.IsNullOrWhiteSpace(meetingRequest.Customer.Position)
            || string.IsNullOrWhiteSpace(meetingRequest.Customer.PostalCode))
        {
            return BadRequest("All customer information must be provided");
        }
        
        //Validerer formatet på kundens email
        if (!meetingRequest.Customer.Email.Contains("@") //skal indeholde @
            || !meetingRequest.Customer.Email.Contains(".")) //Skal indeholde .
        {
            return BadRequest(); //email er ikke korrekt skrevet
        }

        //Backenden sætter oprettelsestidspunktet
        meetingRequest.CreatedAt = DateTime.UtcNow;

        //Backenden sætter status til Pending
        meetingRequest.RequestStatus = "Pending";

        //Henter det valgte tidspunkt
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        //Kontrollerer, at tidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound(); //timeslot findes ikke
        }

        //Reserverer tidspunktet gennem repositoryet
        bool reserved = timeSlotRepository.ReserveTimeSlot(meetingRequest.TimeSlot_Id);

        if (reserved == false)
        {
            return Conflict(); //tidspunktet kan ikke reserveres
        }

        //Sælgeren følger det valgte tidspunkt
        meetingRequest.SalesPerson_Id = timeSlot.SalesPerson_Id;

        //Gemmer forespørgslen
        MeetingRequest createdRequest = meetingRequestRepository.Add(meetingRequest);

        //Returnerer den oprettede forespørgsel
        return Ok(createdRequest);
    }

    
    
    
    [HttpGet("meetingRequest/{meetingRequestId}")]
    //TODO: Forretningslogik
    public ActionResult<List<MeetingRequest>> GetMyRequests(int salesPersonId)
    {
        List<MeetingRequest>? result = meetingRequestRepository.GetMyRequests(salesPersonId);

        if (result == null)
        {
            return NotFound("There is no MeetingRequests");
        }
        
        return Ok("The MeetingRequest has been retrieved");
    }
    
    
    
    /*Opdatere statussen på mødeforespørgslen (godkendelse, afivnsing eller aflysning)*/
    [HttpPut("status/{meetingRequestId}")]
    public ActionResult UpdateStatus(string meetingRequestId, string status)
    {
        // Henter mødeforespørgslen
        MeetingRequest? meetingRequest =
            meetingRequestRepository.GetById(meetingRequestId);

        if (meetingRequest == null)
        {
            return NotFound("Meeting request not found");
        }

        // Henter tidspunktet og sælgeren
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

        if (timeSlot == null || salesPerson == null)
        {
            return NotFound("Time slot or salesperson not found");
        }

        // Definerer TimeSlots' forventede og nye statusser
        string currentStatus;
        string newStatus;

        // Validerer statusskiftet
        if (meetingRequest.RequestStatus == "Pending" && status == "Accepted") //status er den nye status forespørglsen får
        {
            currentStatus = "Reserved";
            newStatus = "Booked";
        }
        else if (meetingRequest.RequestStatus == "Pending" && status == "Rejected")//status er den nye status forespørglsen får
        {
            currentStatus = "Reserved";
            newStatus = "Available";
        }
        else if (meetingRequest.RequestStatus == "Accepted" && status == "Cancelled")//status er den nye status forespørglsen får
        {
            currentStatus = "Booked";
            newStatus = "Available";
        }
        else
        {
            return BadRequest("Invalid status change");
        }

        // Kontrollerer TimeSlots' nuværende status
        if (timeSlot.TimeSlotStatus != currentStatus)
        {
            return Conflict("Invalid time slot status");
        }

        // Opdaterer mødeforespørgslen
        if (!meetingRequestRepository.UpdateStatus(meetingRequestId, status))
        {
            return Conflict("Meeting request could not be updated");
        }

        // Opdaterer tidspunktet
        if (!timeSlotRepository.UpdateStatus(meetingRequest.TimeSlot_Id, currentStatus, newStatus))
        {
            return StatusCode(500, "Meeting request updated, but time slot update failed");
        }

        // Simulerer mailafsendelsen
        try
        {
            EmailNotification notification = emailService.SendStatusNotification(meetingRequest, salesPerson, timeSlot, status);

            if (notification.Status == "Failed")
            {
                return Ok("Status updated, but email failed");
            }
        }
        catch (Exception)
        {
            return Ok("Status updated, but email failed");
        }

        return Ok("Meeting request updated");
    }
    
    
    
    
    /*omarrangere mødet*/
    [HttpPut("reschedule/{meetingRequestId}")]
    public ActionResult RescheduleMeetingRequest(string meetingRequestId, string newTimeSlotId)
    {
        // Henter mødeforespørgslen
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        if (meetingRequest == null)
        {
            return NotFound("The meeting request does not exist");
        }

        // Kontrollerer, at mødet er accepteret
        if (meetingRequest.RequestStatus != "Accepted")
        {
            return Conflict("Only accepted meetings can be rescheduled");
        }

        // Gemmer det oprindelige ID og henter begge tidspunkter
        string oldTimeSlotId = meetingRequest.TimeSlot_Id;

        TimeSlot? oldTimeSlot = timeSlotRepository.GetTimeSlotById(oldTimeSlotId);
        TimeSlot? newTimeSlot = timeSlotRepository.GetTimeSlotById(newTimeSlotId);

        if (oldTimeSlot == null || newTimeSlot == null)
        {
            return NotFound("Time slot does not exist");
        }

        // Validerer tidspunkterne
        if (oldTimeSlot.TimeSlotStatus != "Booked" || newTimeSlot.SalesPerson_Id != meetingRequest.SalesPerson_Id)
        {
            return Conflict("Invalid time slot");
        }

        // Reserverer det nye tidspunkt
        // ReserveTimeSlot kontrollerer allerede status og starttidspunkt
        if (!timeSlotRepository.ReserveTimeSlot(newTimeSlotId))
        {
            return Conflict("The new time slot is not available");
        }

        // Booker det nye tidspunkt
        if (!timeSlotRepository.UpdateStatus(newTimeSlotId, "Reserved", "Booked"))
        {
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Reserved", "Available");
            return Conflict("The new time slot could not be booked");
        }

        // Opdaterer mødeforespørgslens reference
        if (!meetingRequestRepository.UpdateTimeSlot(meetingRequestId, newTimeSlotId))
        {
            timeSlotRepository.UpdateStatus(newTimeSlotId, "Booked", "Available");
            return Conflict("The meeting could not be rescheduled");
        }

        // Frigiver det oprindelige tidspunkt
        if (!timeSlotRepository.UpdateStatus(oldTimeSlotId, "Booked", "Available"))
        {
            return StatusCode(500, "The original time slot could not be released");
        }

        // Opdaterer de lokale objekter
        meetingRequest.TimeSlot_Id = newTimeSlotId;
        newTimeSlot.TimeSlotStatus = "Booked";

        // Håndterer mailnotifikation
        try
        {
            SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

            if (salesPerson == null)
            {
                return Ok("Meeting rescheduled, but email notification failed");
            }

            EmailNotification notification = emailService.SendStatusNotification(meetingRequest, salesPerson, newTimeSlot, "Rescheduled");

            if (notification.Status == "Failed")
            {
                return Ok("Meeting rescheduled, but email notification failed");
            }
        }
        catch (Exception)
        {
            return Ok("Meeting rescheduled, but email notification failed");
        }

        return Ok("The meeting has been rescheduled");
    }
    
}