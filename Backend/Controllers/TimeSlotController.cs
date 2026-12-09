using System.Data;
using Backend.Repositories;
using Core;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;
[ApiController]
[Route("[controller]")]

public class TimeSlotController : ControllerBase
{ 
    // Controlleren bruger interfacet i stedet for et bestemt repository
    //Det kaldes Dependency Inversion og gør det muligt at skifte mellem Memory og MongoDB
    private readonly ITimeSlotRepository timeSlotRepository; 
    
    // Dependency Injection: Repository modtages gennem constructoren - vi "giver det" i program.cs
    public TimeSlotController (ITimeSlotRepository timeSlotRepository)
    { 
        // Gemmer repository, så det kan bruges i controllerens metoder
        this.timeSlotRepository = timeSlotRepository;
    }

    /*Hent ledige timeslots udfra sælger_id*/
    [HttpGet("salesperson/{salesPersonId}")]
    public ActionResult<List<TimeSlot>> GetAvailableTimeSlotsBySalesPerson(string salesPersonId)
    {
        //Henter alle ledige tidspunkter for sælgeren
        List<TimeSlot> timeSlots = timeSlotRepository.GetAvailableTimeSlots(salesPersonId);

        //Returnerer listen til frontend (den kan være tom)
        return timeSlots;
    }

    [HttpGet("timeSlot/{timeSlotId}")]
    public ActionResult<TimeSlot>GetTimeSlotById(string timeSlotId)
    {
        TimeSlot? result = timeSlotRepository.GetTimeSlotById(timeSlotId);

        if (result == null)
        {
            return NotFound("TimeSlot not found");
        }
        return result;
    }
    
    /*definere http get endpoint hvor sælgerens id modtages som en route parameter*/
    [HttpGet("all/{salesPersonId}")]
    public ActionResult<List<TimeSlot>> GetAllTimeSlotsBySalesPerson(string salesPersonId)
    {
        //finder sælgerens timeslots udfra personens id, mend metoden GetAllTimeslotsBySalesPerson i timeslot repository'et
        List<TimeSlot> timeSlots = timeSlotRepository.GetAllTimeSlotsBySalesPerson(salesPersonId);
        
        //returnere listen til frotnend med 200 ok - listen kan være tom hvis sælgeren ikke har nogle timeslots
        return timeSlots;
    }

    [HttpPost]
    public ActionResult<TimeSlot> CreateNewTimeSlot(TimeSlot timeSlot)
    {
        //kontrollerer om tidspunktet ligger i fremtiden
        if (timeSlot.StartTime <= DateTime.UtcNow)
        {
            return BadRequest("The time slot must be in the future");
        }

        //Kontrollerer om sluttidspunktet ligger efter starttidspunktet
        if (timeSlot.EndTime <= timeSlot.StartTime)
        {
            return BadRequest("End time must be after start time");
        }

        //kontrollerer at statussen er gyldig ved oprettelse
        if (timeSlot.TimeSlotStatus != "Available" && timeSlot.TimeSlotStatus != "Blocked")
        {
            return BadRequest("Invalid time slot status");
        }

        //Forsøger at oprette tidspunktet ved at kalde CreateNewTimeSlot i timeslotrepository'et, og sender objektet med
        TimeSlot? createdTimeSlot = timeSlotRepository.CreateNewTimeSlot(timeSlot);

        //kontrollere om repository'et returnere null
        if (createdTimeSlot == null)
        {
            //returnere 409 conflict som efterfølgende vises i frontend
            return Conflict("The time slot overlaps an existing time slot"); 
        }

        //returnere 201 created med det nyoprettede timeslot objekt
        return StatusCode(201, createdTimeSlot);
    }
    
    
    // Definerer et HTTP PUT-endpoint til opdatering af et TimeSlots status modtager timeslot id som route parameter
    
    //TODO: ændre til queryparameter
    [HttpPut("{timeSlotId}/status")]
    public ActionResult UpdateStatus(string timeSlotId, [FromBody] Dictionary<string, string> statusData)
    {
        //Kontrollerer om begge nøgler findes i Dictionary og gemmer deres værdier i lokale variabler
        if (!statusData.TryGetValue("currentStatus", out string? currentStatus) || !statusData.TryGetValue("newStatus", out string? newStatus))
        {
            //Returnerer 400 Bad Request, hvis statusoplysningerne mangler
            return BadRequest("Missing status information");
        }

        //kontrollerer at statusændringen er tilladt - tillader kun ændringer mellem Available og Blocked
        if (!((currentStatus == "Available" && newStatus == "Blocked") || (currentStatus == "Blocked" && newStatus == "Available")))
        {
            return BadRequest("Invalid status change");
        }

        //kalder repositoryets UpdateStatus-metode med tidspunktets Id, den forventede nuværende status og den ønskede nye status
        bool result = timeSlotRepository.UpdateStatus(timeSlotId, currentStatus, newStatus);

        //Kontrollerer om opdateringen mislykkedes
        if (!result)
        {
            //returnerer 409 Conflict med en fejlbesked til frontend
            return Conflict("The time slot could not be updated");
        }

        //returnerer 200 OK, da tidspunktets status er blevet opdateret
        return Ok("The time slot is updated");
    }
}