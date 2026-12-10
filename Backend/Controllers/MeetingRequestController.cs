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
    
    
    /*henter en sælgers mødeforespørgsler*/
    [HttpGet("salesperson/{salesPersonId}")] //definere http get endpoint hvor sælgerens id modtages som route parameter
    public ActionResult<List<MeetingRequest>> GetMyRequests(string salesPersonId)
    {
        //kalder meetingrequestrepository med getmyrequests for at hente alle mødeforespørgsler knyttet til en sælger
        List<MeetingRequest> result = meetingRequestRepository.GetMyRequests(salesPersonId);

        //returnere 200 ok med listen af forespørgsler - den kan også være tom
        return Ok(result);
    }
    
    
    
    /*Opdatere statussen på mødeforespørgslen (godkendelse, afivsning eller annullering)*/
    [HttpPut("status/{meetingRequestId}")] //definere http put endpoint - tager mødeforespørgslens id som route parameter og ønsket status som query parameter
    public ActionResult UpdateStatus(string meetingRequestId, string status)
    {
        //Henter mødeforespørgslen i repositoryet med GetById
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        //kontrollerer om mødeforespørgslen findes
        if (meetingRequest == null)
        {
            return NotFound("Meeting request not found");
        }

        //henter det timeslot der er knyttet til forespørgslen ud fra dens timeslot id
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        //henter den sælgeren til forespørgslen udfra salesperson id
        SalesPerson? salesPerson = salesPersonRepository.GetSalesPersonById(meetingRequest.SalesPerson_Id);

        //tjekker om tidspunktet eller sælgeren findes
        if (timeSlot == null || salesPerson == null)
        {
            return NotFound("Time slot or salesperson not found");
        }

        //deklarerer to lokale varialber til opbevaring af timeslottets nuværende status og den nye ønsket status
        string currentStatus;
        string newStatus;

        /*Validerer statusskiftet*/
        //hvis forespørgslen godkendes 
        if (meetingRequest.RequestStatus == "Pending" && status == "Accepted") //"status" er den nye status forespørglsen får
        {
            currentStatus = "Reserved";
            newStatus = "Booked";
        }
        //hvis forespørgslen afvises
        else if (meetingRequest.RequestStatus == "Pending" && status == "Rejected")//"status" er den nye status forespørglsen får
        {
            currentStatus = "Reserved";
            newStatus = "Available";
        }
        // hvis forespørgslen annulleres
        else if (meetingRequest.RequestStatus == "Accepted" && status == "Cancelled")//"status" er den nye status forespørglsen får
        {
            currentStatus = "Booked";
            newStatus = "Available";
        }
        //hvis der anvendes en status vi ikke har defineret på forhånd - sender 400 badrequest
        else
        {
            return BadRequest("Invalid status change");
        }

        //Kontrollerer om TimeSlottets faktiske status matcher den forventede nuværende status
        if (timeSlot.TimeSlotStatus != currentStatus)
        {
            //returnere 409 conflict hvis statusserne ikke matcher
            return Conflict("Invalid time slot status");
        }

        // Opdaterer mødeforespørgslen ved at kalde updatestatus på meetingrequestrepository
        if (!meetingRequestRepository.UpdateStatus(meetingRequestId, status))
        {
            return Conflict("Meeting request could not be updated");
        }

        //Opdaterer tidspunktet ved at kalde timeslotrepository med updatetatus
        if (!timeSlotRepository.UpdateStatus(meetingRequest.TimeSlot_Id, currentStatus, newStatus))
        {
            return StatusCode(500, "Meeting request updated, but time slot update failed");
        }

        //forsøger at simulerer mailafsendelsen af en statusnotifikation til kunden
        try
        {
            EmailNotification notification =
                emailService.SendStatusNotification(meetingRequest, salesPerson, timeSlot, status);

            //Kontrollerer om mailafsendelsen mislykkedes
            if (notification.Status == "Failed")
            {
                return Ok("Mødeforespørgslen er opdateret, men mailafsendelsen mislykkedes.");
            }
        }
        catch (Exception ex)
        {
            //Udskriver fejlen i backend-terminalen
            Console.WriteLine($"Email error: {ex.Message}");

            return Ok("Mødeforespørgslen er opdateret, men mailafsendelsen mislykkedes.");
        }

        //Begge statusændringer og mailsimuleringen er gennemført
        return Ok("Mødeforespørgslen er opdateret, og mailafsendelsen er simuleret.");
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
        
        //frigiver det oprindelige tidspunkt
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
                return Ok("Mødet er blevet flyttet, men e-mail-beskeden kunne ikke sendes");
            }

            EmailNotification notification = emailService.SendStatusNotification(meetingRequest, salesPerson, newTimeSlot, "Rescheduled");

            if (notification.Status == "Failed")
            {
                return Ok("Mødet er blevet flyttet, men e-mail-beskeden blev ikke sendt");
            }
        }
        catch (Exception)
        {
            return Ok("Mødet er blevet flyttet, men e-mail-beskeden blev ikke sendt");
        }

        return Ok("Mødet er rykket, og mailafsendelsen er simuleret.");
    }
    
    
    
    /*afslut en mødeforespørgsel - gøres når mødet er afholdt*/
    [HttpPut("closed/request/{meetingRequestId, salesPersonId}")]
    public ActionResult<bool>CompleteMeetingRequest(string meetingRequestId, string? note, string salesPersonId)
    {
        //Henter mødeforespørgslen ud fra Id
        MeetingRequest? meetingRequest = meetingRequestRepository.GetById(meetingRequestId);

        //Kontrollerer om mødeforespørgslen eksisterer
        if (meetingRequest == null) 
        {
            return NotFound("Meeting request does not exist");
        }

        //Henter det tilknyttede timeslot
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(meetingRequest.TimeSlot_Id);

        //Kontrollerer om tidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound("Time slot does not exist");
        }

        //TODO: skriv forretningsreglerne
        //Validerer de tre forretningsregler
        if (meetingRequest.RequestStatus != "Accepted" ||
            timeSlot.StartTime >= DateTime.UtcNow ||
            meetingRequest.SalesPerson_Id != salesPersonId)
            
        {
            return Conflict("Meeting request cannot be completed");
        }

        //Afslutter mødeforespørgslen gennem repositoryet
        bool completed = meetingRequestRepository.CompleteMeetingRequest(meetingRequestId, note);

        if (!completed)
        {
            return Conflict("Meeting request could not be completed");
        }

        return Ok(completed);
       
    }

}