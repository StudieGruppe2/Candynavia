using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core;

// Klassen repræsenterer en kundes mødeforespørgsel og har ansvar for at strukturere forespørgslens data:
// kundeoplysninger, mødeformål, status og tilknytning til sælger og tidspunkt
public class MeetingRequest
{
    //Dokumentets unikke Id, som genereres af MongoDB-driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? MeetingRequest_Id { get; set; }

    //Kunden skal angive formålet med mødeforespørgslen, så sælgeren ved hvad kunden ønsker at tale om
    [Required(ErrorMessage = "Beskriv formålet med mødet.")]
    [BsonElement("Description")]
    public string Description { get; set; } = "";

    //Mulige statusser:
    //Pending
    //Accepted
    //Rejected
    //Cancelled
    //Completed
    [BsonElement("RequestStatus")]
    public string RequestStatus { get; set; } = "";

    //Tidspunktet for oprettelse af mødeforespørgslen
    [BsonElement("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    //Kunden skal give samtykke, før forespørgslen kan sendes.
    [Range(typeof(bool), "true", "true", 
        ErrorMessage = "Du skal give samtykke for at sende forespørgslen.")]
    [BsonElement("Consent")]
    public bool Consent { get; set; } = false;

    //Sælgerens notat om det afholdte møde
    [BsonElement("Note")]
    public string Note { get; set; } = "";

    //Reference til det valgte mødetidspunkt
    [BsonElement("TimeSlot_Id")]
    public string TimeSlot_Id { get; set; } = "";

    //Reference til den tilknyttede sælger
    //Tildeles af backend ud fra det valgte tidspunkt
    [BsonElement("SalesPerson_Id")]
    public string? SalesPerson_Id { get; set; }

    // Kundens oplysninger gemmes som et embedded document
    // Starter som et tomt Customer-objekt (i stedet for null), så inputfelterne i RequestWindow har et objekt at gemme kundens indtastninger i
    [Required]
    [BsonElement("Customer")]
    public Customer Customer { get; set; } =  new Customer();

    //E-mailnotifikationer gemmes som et embedded array
    [BsonElement("EmailNotifications")]
    public List<EmailNotification> EmailNotifications { get; set; } = new();
}