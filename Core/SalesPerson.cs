using System.ComponentModel;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Core;

// Klassen repræsenterer en sælger i systemet og de oplysninger der bruges til identifikation, kontakt og login
public class SalesPerson : User
{
    // Sælgerens unikke ID
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? SalesPerson_Id { get; set; }

    [Required(ErrorMessage = "Navn skal udfyldes")]
    [BsonElement("Name")]
    public string Name { get; set; } = "";

    // Telefonnummer gemmes som string, så det kan indeholde landekode og foranstillede nuller
    [Required(ErrorMessage = "Telefonnummer skal udfyldes")]
    [Phone(ErrorMessage = "Indtast et gyldigt telefonnummer")]
    [BsonElement("Phone")] //TODO: har vi en valideringen på det her og er det muligt at skrive + og foranstillede nuller??
    public string Phone { get; set; } = "";
    
    public string? Region { get; set; }

    //Sælgerens stilling i virksomheden
    [Required(ErrorMessage = "Stilling skal udfyldes")]
    [BsonElement("Position")]
    public string Position { get; set; } = "";
}