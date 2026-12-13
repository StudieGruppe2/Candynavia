using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Core; 
// Basisklasse for brugere, der kan logge ind (SalesPerson og Admin arver fra den)


public class User
{
    //validerer på email feltet i loginpage
    [Required(ErrorMessage = "E-mail skal udfyldes")]
    [EmailAddress(ErrorMessage = "Indtast en gyldig e-mail")]
    [BsonElement("Email")]
    public string Email { get; set; } = "";


    //validerer på password feltet på loginpage
    [Required(ErrorMessage = "Adgangskode skal udfyldes")]
    [BsonElement("Password")]
    public string Password { get; set; } = "";
}