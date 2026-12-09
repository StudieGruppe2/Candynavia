using System.ComponentModel;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using System.Dynamic;

namespace Core;

public class User
{
    //validere på email feltet i loginpage
    [Required(ErrorMessage = "E-mail skal udfyldes")]
    [EmailAddress(ErrorMessage = "Indtast en gyldig e-mail")]
    [BsonElement("Email")]
    public string Email { get; set; } = "";


    //validere på password feltet på loginpage
    [Required(ErrorMessage = "Adgangskode skal udfyldes")]
    [BsonElement("Password")]
    public string Password { get; set; } = "";
}