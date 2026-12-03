using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core;

public class MeetingRequest
{
    // Dokumentets unikke ID, som genereres af MongoDB-driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? MeetingRequest_Id { get; set; }

    // Kundens formål med henvendelsen
    [BsonElement("Description")]
    public string Description { get; set; } = "";

    // Mulige statusser: Pending, Accepted, Rejected og Cancelled
    [BsonElement("RequestStatus")]
    public string RequestStatus { get; set; } = "";

    // Tidspunktet for oprettelse af mødeforespørgslen
    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    // Kundens samtykke
    [BsonElement("Consent")]
    public bool Consent { get; set; } = false;

    // Reference til det valgte mødetidspunkt
    [BsonElement("TimeSlot_Id")]
    public string TimeSlot_Id { get; set; }

    // Reference til den tilknyttede sælger
    [BsonElement("SalesPerson_Id")]
    public int SalesPerson_Id { get; set; }

    // Kundens oplysninger gemmes som et embedded document
    [BsonElement("Customer")]
    public Customer Customer { get; set; } = new Customer();
    
    //emailbeskeden gemmes som embedded array
    [BsonElement("EmailNotifications")]
    public List<EmailNotification> EmailNotifications { get; set; } = new();
}