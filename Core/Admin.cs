using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Core;

//Klassen repræsenterer en Administrator i systemet og de oplysninger der bruges til identifikation, kontakt og login
public class Admin : User
{
    // Dokumentets unikke Id, som genereres af MongoDB-driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Admin_Id {get; set;}
}