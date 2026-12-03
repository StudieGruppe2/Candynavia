using System.ComponentModel;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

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

    [Required(ErrorMessage = "E-mail skal udfyldes")]
    [EmailAddress(ErrorMessage = "Indtast en gyldig e-mail")]
    [BsonElement("Email")]
    public string Email { get; set; } = "";

    // Telefonnummer gemmes som string, så det kan
    // indeholde landekode og foranstillede nuller
    [BsonElement("Phone")]
    public string Phone { get; set; } = "";

    // Sælgerens stilling i virksomheden
    [BsonElement("Position")]
    public string Position { get; set; } = "";

    [Required(ErrorMessage = "Adgangskode skal udfyldes")]
    // Anvendes til autentificering ved login
    [BsonElement("Password")]
    public string Password { get; set; } = "";
}