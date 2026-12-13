using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Core;

// Klassen repræsenterer en Adminnistrator i systemet og de oplysninger der bruges til identifikation, kontakt og login
public class Admin : User
{
    // Dokumentets unikke ID, som genereres af MongoDB-driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Admin_Id {get; set;}

    [BsonElement("Name")]
    public string Name {get; set;} = "";
    
}