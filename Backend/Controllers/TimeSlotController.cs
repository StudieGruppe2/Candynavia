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

    [HttpGet("all/{salesPersonId}")]
    public ActionResult<List<TimeSlot>> GetAllTimeSlotsBySalesPerson(int salesPersonId)
    {
        List<TimeSlot> timeSlots = timeSlotRepository.GetAllTimeSlotsBySalesPerson(salesPersonId);
        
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

        // Forsøger at oprette tidspunktet
        TimeSlot? createdTimeSlot = timeSlotRepository.CreateNewTimeSlot(timeSlot);

        if (createdTimeSlot == null)
        {
            return Conflict("The time slot overlaps an existing time slot");
        }

        return StatusCode(201, createdTimeSlot);
    }
    
    
    [HttpPut("{timeSlotId}/status")]
    public ActionResult UpdateStatus(
        string timeSlotId,
        string currentStatus,
        string newStatus)
    {
        // Kontrollerer, at statusændringen er tilladt
        if (!((currentStatus == "Available" && newStatus == "Blocked") ||
              (currentStatus == "Blocked" && newStatus == "Available")))
        {
            return BadRequest("Invalid status change");
        }

        bool result = timeSlotRepository.UpdateStatus(
            timeSlotId, currentStatus, newStatus);

        if (!result)
        {
            return Conflict("The time slot could not be updated");
        }

        return Ok("The time slot is updated");
    }
}