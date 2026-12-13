using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

namespace Core;

//klassen repræsenterer kundens kontakt- og virksomhedsoplysninger i forbindelse med en mødeforespørgsel
public class Customer
{
    //Customer har ikke et selvstændigt Id, da kunden gemmes som et embedded document i MeetingRequest
    
    //Kundens navn skal udfyldes
    [Required(ErrorMessage = "Indtast dit navn.")]
    [BsonElement("Name")]
    public string Name { get; set; } = "";

    //Kundens e-mail skal udfyldes og have et gyldigt format
    [Required(ErrorMessage = "Indtast din e-mail.")]
    [EmailAddress(ErrorMessage = "Indtast en gyldig e-mail.")]
    [BsonElement("Email")]
    public string Email { get; set; } = "";

    //Kundens telefonnummer skal udfyldes og have et gyldigt format
    [Required(ErrorMessage = "Indtast dit telefonnummer.")]
    [Phone(ErrorMessage = "Indtast et gyldigt telefonnummer.")]
    [BsonElement("Phone")]
    public string Phone { get; set; } = "";

    //Navnet på kundens virksomhed skal udfyldes
    [Required(ErrorMessage = "Indtast virksomhedens navn.")]
    [BsonElement("Company")]
    public string Company { get; set; } = "";

    //Kundens jobstilling i virksomheden skal udfyldes
    [Required(ErrorMessage = "Indtast din stilling.")]
    [BsonElement("Position")]
    public string Position { get; set; } = "";

    //Kundens postnummer som overføres fra postnummersøgningen i Contact
    [Required(ErrorMessage = "Kundens postnummer mangler")]
    [BsonElement("PostalCode")]
    public string PostalCode { get; set; } = "";
}