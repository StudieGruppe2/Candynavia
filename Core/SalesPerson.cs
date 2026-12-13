using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Core;

// Klassen repræsenterer en sælger i systemet og de oplysninger der bruges til identifikation, kontakt og login
public class SalesPerson : User
{
    // Sælgerens unikke Id som generes af mongodb driveren ved oprettelse af objekt
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? SalesPerson_Id { get; set; }

    [Required(ErrorMessage = "Navn skal udfyldes")]
    [BsonElement("Name")]
    public string Name { get; set; } = "";

    //Telefonnummer gemmes som string, så det kan indeholde landekode og foranstillede nuller
    [Required(ErrorMessage = "Telefonnummer skal udfyldes")]
    [Phone(ErrorMessage = "Indtast et gyldigt telefonnummer")]
    [BsonElement("Phone")]
    public string Phone { get; set; } = "";
    
    //bruges til at kategorisere postnumrene i større salgsområder - er ikke et krav da en sælger kan oprettes uden salgsområder
    [BsonElement("Region")]
    public string? Region { get; set; }

    //Sælgerens stilling i virksomheden
    [Required(ErrorMessage = "Stilling skal udfyldes")]
    [BsonElement("Position")]
    public string Position { get; set; } = "";
}