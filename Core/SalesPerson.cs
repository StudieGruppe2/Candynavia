using MongoDB.Bson.Serialization.Attributes;

namespace Core;

// Klassen repræsenterer en sælger i systemet og de
// oplysninger, der bruges til identifikation, kontakt og login.
public class SalesPerson
{
    // Sælgerens unikke ID
    [BsonId]
    public int SalesPerson_Id { get; set; }

    [BsonElement("Name")]
    public string Name { get; set; } = "";

    [BsonElement("Email")]
    public string Email { get; set; } = "";

    // Telefonnummer gemmes som string, så det kan
    // indeholde landekode og foranstillede nuller
    [BsonElement("Phone")]
    public string Phone { get; set; } = "";

    // Sælgerens stilling i virksomheden
    [BsonElement("Position")]
    public string Position { get; set; } = "";

    // Anvendes til autentificering ved login
    [BsonElement("Password")]
    public string Password { get; set; } = "";
}