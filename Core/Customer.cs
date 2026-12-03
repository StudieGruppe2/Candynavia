using MongoDB.Bson.Serialization.Attributes;

namespace Core;

// Klassen repræsenterer kundens kontakt- og virksomhedsoplysninger
// i forbindelse med en mødeforespørgsel.

public class Customer
{
    // Customer har ikke et selvstændigt ID, da kunden gemmes
    // som et embedded document i MeetingRequest.
    // Dette forenkler datamodellen og reducerer behovet
    // for databaseopslag.

    [BsonElement("Name")]
    public string Name { get; set; } = "";

    [BsonElement("Email")]
    public string Email { get; set; } = "";

    [BsonElement("Phone")]
    public string Phone { get; set; } = "";

    [BsonElement("Company")]
    public string Company { get; set; } = "";

    // Kundens jobstilling i virksomheden
    [BsonElement("Position")]
    public string Position { get; set; } = "";

    [BsonElement("PostalCode")]
    public string PostalCode { get; set; } = "";
}