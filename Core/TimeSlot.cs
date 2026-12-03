using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core;

// Klassen repræsenterer et afgrænset tidsinterval 
// i en sælgers kalender.
public class TimeSlot
{
    // Unikt ID, som genereres af MongoDB-driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? TimeSlot_Id { get; set; }

    [Required(ErrorMessage = "Time Slot start time is required")]
    // Mødetidspunktets start og slut gemmes i UTC
    [BsonElement("StartTime")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Time Slot end time is required")]
    [BsonElement("EndTime")]
    public DateTime EndTime { get; set; }

    // Mulige statusser:
    // Available: Tidspunktet er ledigt
    // Reserved: Tidspunktet har en afventende mødeforespørgsel
    // Blocked: Sælgeren har gjort tidspunktet utilgængeligt
    // Booked: Der er aftalt et møde på tidspunktet
    [Required(ErrorMessage = "Status is required")]
    [BsonElement("TimeSlotStatus")]
    public string TimeSlotStatus { get; set; } = "";

    // Reference til den sælger, som tidspunktet tilhører
    [BsonElement("SalesPerson_Id")]
    public int SalesPerson_Id { get; set; }
}