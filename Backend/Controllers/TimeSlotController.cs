using Backend.Repositories;
using Core;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class TimeSlotController : ControllerBase
{
    //Controlleren afhænger af repository-interfaces frem for konkrete repository-klasser
    //Dette følger Dependency Inversion-princippet og gør det muligt at skifte mellem Memory- og MongoDB-implementeringer uden at ændre controlleren
    private readonly ITimeSlotRepository timeSlotRepository;
    private readonly ISalesPersonRepository salesPersonRepository;


    //Dependency Injection gennem constructoren.
    //Controlleren modtager de afhængigheder, der er registreret i Program.cs.
    public TimeSlotController(ITimeSlotRepository timeSlotRepository, ISalesPersonRepository salesPersonRepository)
    {
        // Gemmer de modtagne referencer i instansvariablerne, så de kan anvendes i controllerens metoder
        this.timeSlotRepository = timeSlotRepository;
        this.salesPersonRepository = salesPersonRepository;
    }


    // Kun fremtidige tider medtages
    // Henter en sælgers ledige mødetidspunkter, som ligger i fremtiden 
    // Bruges, når kunden vælger et tidspunkt (RequestWindow), og når sælgeren flytter et møde (MeetingRequestInfoWindow)
    [HttpGet("salesperson/{salesPersonId}")]
    public ActionResult<List<TimeSlot>> GetAvailableTimeSlotsBySalesPerson(string salesPersonId)
    {
        // Henter sælgerens ledige mødetidspunkter gennem repositoriet
        List<TimeSlot> timeSlots = timeSlotRepository.GetAvailableTimeSlots(salesPersonId);

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(timeSlots);
    }


    /*Henter et specifikt mødetidspunkt ud fra Id*/
    //Bruges i MeetingRequestInfoWindow til at hente mødeforespørgslens tilknyttede mødetidspunkt og det nye tidspunkt efter omarrangering.
    [HttpGet("timeSlot/{timeSlotId}")]
    public ActionResult<TimeSlot> GetTimeSlotById(string timeSlotId)
    {
        // Henter mødetidspunktet gennem repositoriet
        TimeSlot? timeSlot = timeSlotRepository.GetTimeSlotById(timeSlotId);

        // Kontrollere om mødetidspunktet eksisterer
        if (timeSlot == null)
        {
            return NotFound();
        }

        // Returnerer 200 OK sammen med det fundne mødetidspunkt
        return Ok(timeSlot);
    }

    
    /*Henter alle mødetidspunkter tilknyttet en bestemt sælger */
    //Bruges i CalendarPage til at indlæse og opdatere sælgerens kalender med alle sælgerens mødetidspunkter
    [HttpGet("all/{salesPersonId}")]
    public ActionResult<List<TimeSlot>> GetAllTimeSlotsBySalesPerson(string salesPersonId)
    {
        // Henter alle sælgerens mødetidspunkter gennem repositoriet
        List<TimeSlot> timeSlots = timeSlotRepository.GetAllTimeSlotsBySalesPerson(salesPersonId);

        // Returnerer 200 OK sammen med listen, som kan være tom
        return Ok(timeSlots);
    }


    /*Opretter et nyt mødetidspunkt*/
    //Bruges i CalendarPage, når sælgeren opretter et ledigt eller blokeret mødetidspunkt
    [HttpPost]
    public ActionResult<TimeSlot> CreateNewTimeSlot(TimeSlot timeSlot)
    {

        // Kontrollerer, om mødetidspunktet har et sælger-Id,
        // og om Id'et refererer til en eksisterende sælger i databasen
        if (string.IsNullOrWhiteSpace(timeSlot.SalesPerson_Id) ||
            salesPersonRepository.GetSalesPersonById(timeSlot.SalesPerson_Id) == null)
        {
            return BadRequest();
        }


       //Kontrollerer, om start og sluttidspunktet er gyldige
       //(starttidspunkt ligger i fremtiden og sluttidspunkt ligger efter starttidspunkt)
        if (timeSlot.StartTime <= DateTime.UtcNow ||
            timeSlot.EndTime <= timeSlot.StartTime)
        {
            return BadRequest();
        }
        

        //Kontrollerer, om mødetidspunktet har en gyldig status ved oprettelse.
        //Et nyt mødetidspunkt kan kun have statussen Available eller Blocked.
        if (timeSlot.TimeSlotStatus != "Available" &&
            timeSlot.TimeSlotStatus != "Blocked")
        {
            return BadRequest();
        }

        //Forsøger at oprette mødetidspunktet gennem repositoriet
        TimeSlot? createdTimeSlot = timeSlotRepository.CreateNewTimeSlot(timeSlot);

        //Kontrollerer, om mødetidspunktet blev oprettet
        //Repository-metoden returnerer null, hvis tidspunktet overlapper et eksisterende tidspunkt.
        if (createdTimeSlot == null)
        {
            return Conflict();
        }

        //Returnerer 201 Created sammen med det oprettede mødetidspunkt
        return StatusCode(201, createdTimeSlot);
    }


    /*Opdaterer statussen på et mødetidspunkt. Modtager tidspunktets Id som route parameter og statusserne som query parameters. */
    //Bruges i CalendarPage, når sælgeren blokerer eller frigiver et tidspunkt
    [HttpPut("{timeSlotId}/status")]
    public ActionResult UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        // Kontrollerer, om statusændringen er tilladt
        // Tillader kun ændringer mellem Available og Blocked
        if (!((currentStatus == "Available" && newStatus == "Blocked") ||
              (currentStatus == "Blocked" && newStatus == "Available")))
        {
            return BadRequest();
        }

        // Opdaterer mødetidspunktets status gennem repositoriet ud fra den forventede nuværende status og den ønskede nye status.
        bool updated = timeSlotRepository.UpdateStatus(timeSlotId, currentStatus, newStatus);

        // Kontrollerer om opdateringen lykkedes
        if (!updated)
        {
            return Conflict();
        }

        // Returnerer 200 OK, da mødetidspunktets status er opdateret
        return Ok();
    }
}