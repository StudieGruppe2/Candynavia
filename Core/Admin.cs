using System.ComponentModel;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using System.Dynamic;

namespace Core;

// Klassen repræsenterer en Adminnistrator i systemet og de oplysninger der bruges til identifikation, kontakt og login
public class Administrator
{

     // Dokumentets unikke ID, som genereres af MongoDB-driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
     public string? Admin_Id {get; set;}

    [BsonElement("Name")]
    public string Name {get; set;} = "";

    [BsonElement("Email")]
    public string Email { get; set; } = "";


    //validere på password feltet på loginpage
    [Required(ErrorMessage = "Adgangskode skal udfyldes")]
    [BsonElement("Password")]
    public string Password { get; set; } = "";
}
