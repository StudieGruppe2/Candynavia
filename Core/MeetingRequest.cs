using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core;

//klassen repræsentere en kundes mødeforespørgsel og har ansvar for at strukturere mødeforespørgslens data, herunder kundeoplysninger, mødeformål, status, oprettelsestidspunkt og tilknytning til sælger og timeslot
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
    
    [BsonElement("Note")]
    public string Note { get; set; } = "";

    // Reference til det valgte mødetidspunkt
    [BsonElement("TimeSlot_Id")]
    public string TimeSlot_Id { get; set; }

    // Reference til den tilknyttede sælger
    [BsonElement("SalesPerson_Id")]
    public string? SalesPerson_Id { get; set; }

    // Kundens oplysninger gemmes som et embedded document
    [BsonElement("Customer")]
    public Customer Customer { get; set; } = new Customer();
    
    //emailbeskeden gemmes som embedded array
    [BsonElement("EmailNotifications")]
    public List<EmailNotification> EmailNotifications { get; set; } = new();
}