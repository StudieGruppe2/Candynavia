using System.ComponentModel;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Core;

// Klassen repræsenterer en sælger i systemet og de oplysninger der bruges til identifikation, kontakt og login
public class SalesPerson
{
    // Sælgerens unikke ID
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? SalesPerson_Id { get; set; }

    [BsonElement("Name")]
    public string Name { get; set; } = "";

    //validere på email feltet i loginpage
    [Required(ErrorMessage = "E-mail skal udfyldes")]
    [EmailAddress(ErrorMessage = "Indtast en gyldig e-mail")]
    [BsonElement("Email")]
    public string Email { get; set; } = "";

    // Telefonnummer gemmes som string, så det kan indeholde landekode og foranstillede nuller
    [BsonElement("Phone")] //TODO: har vi en valideringen på det her og er det muligt at skrive + og foranstillede nuller??
    public string Phone { get; set; } = "";

    //Sælgerens stilling i virksomheden
    [BsonElement("Position")]
    public string Position { get; set; } = "";

    //validere på password feltet på loginpage
    [Required(ErrorMessage = "Adgangskode skal udfyldes")]
    [BsonElement("Password")]
    public string Password { get; set; } = "";
}