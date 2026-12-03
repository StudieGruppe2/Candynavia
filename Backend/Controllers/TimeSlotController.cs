using System.Data;
using Backend.Repositories;
using Core;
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
    public ActionResult<List<TimeSlot>> GetAvailableTimeSlotsBySalesPerson(int salesPersonId)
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

    [HttpGet("timeSlot/{salesPersonId}")]
    public ActionResult<List<TimeSlot>> GetAllTimeSlotsBySalesPerson(int salesPersonId)
    {
        List<TimeSlot> timeSlots = timeSlotRepository.GetAllTimeSlotsBySalesPerson(salesPersonId);

        if (timeSlots.Count == 0)
        {
            return  NotFound("TimeSlots not found");
        }
        return timeSlots;
    }

    [HttpPost("timeslot")]
    public ActionResult<TimeSlot> CreateNewTimeSlot(TimeSlot timeSlot)
    {
        //Kontrollere at tidspunktet ligger i fremtiden
        if (timeSlot.StartTime <= DateTime.UtcNow)
        {
            return BadRequest("The time slot must be in the future");
        }

        //Kontrollerer at sluttidspunktet ligger efter starttidspunktet
        if (timeSlot.EndTime <= timeSlot.StartTime)
        {
            return BadRequest("End time must be after start time");
        }

        // Kontrollerer, at den valgte status er gyldig
        if (timeSlot.TimeSlotStatus != "Available" && timeSlot.TimeSlotStatus != "Blocked")
        {
            return BadRequest("Invalid time slot status");
        }

        //Forsøger at oprette et nyt TimeSlot gennem repositoryet
        TimeSlot? createdTimeSlot = timeSlotRepository.CreateNewTimeSlot(timeSlot);

        //hvis tidspunktet overlapper et eksisterende TimeSlot
        if (createdTimeSlot == null)
        {
            return Conflict("The time slot overlaps an existing time slot");
        }

        //Returnerer det oprettede TimeSlot med statuskode 201
        return StatusCode(201, createdTimeSlot);
    }
    
    

    public ActionResult UpdateStatus(string timeSlotId, string currentStatus, string newStatus)
    {
        if (newStatus != "Available" && newStatus != "Blocked")
        {
            return BadRequest("Invalid time slot status");
        }
        
        bool result = timeSlotRepository.UpdateStatus(timeSlotId, currentStatus, newStatus);

        if (!result)
        {
            return NotFound("The time slot not found");
        }
        
        return Ok("The time slot is updated");
    }
    
    
}