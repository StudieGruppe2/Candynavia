using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core;

// Klassen repræsenterer et postnummerområde og dets tilknytning til den geografisk ansvarlige sælger
public class PostalCodeArea
{
    // Unikt ID for postnummerområdet
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? PostalCodeArea_Id { get; set; }

    // Gemmes som string, da postnummeret ikke anvendes til beregninger
    [BsonElement("PostalCode")]
    public string PostalCode { get; set; } = "";

    // Navnet på byen, som postnummeret tilhører
    [BsonElement("CityName")]
    public string CityName { get; set; } = "";

    // Nullable value type, da et postnummerområde
    // midlertidigt kan være uden en ansvarlig sælger
    [BsonElement("SalesPerson_Id")]
    public string? SalesPerson_Id { get; set; }
}