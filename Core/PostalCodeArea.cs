using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Core;

//Klassen repræsenterer et postnummerområde og dets tilknytning til den geografisk ansvarlige sælger
public class PostalCodeArea
{
    //Unikt Id for postnummerområdet som generes af mongodb driveren
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? PostalCodeArea_Id { get; set; }

    //Postnummeret identificerer postnummerområdet og skal være udfyldt
    [Required(ErrorMessage = "Postnummer skal udfyldes")]
    [BsonElement("PostalCode")]
    public string PostalCode { get; set; } = "";

    //Navnet på byen som postnummeret tilhører
    [Required(ErrorMessage = "Bynavn skal udfyldes")]
    [BsonElement("CityName")]
    public string CityName { get; set; } = "";

    //Nullable string, da et postnummerområde midlertidigt kan være uden en ansvarlig sælger
    [BsonElement("SalesPerson_Id")]
    public string? SalesPerson_Id { get; set; }
    
    
    /*Finder landsdelen ud fra postnummeret*/
    public string GetRegion()
    {
        //Konverterer postnummeret til int for at kunne sammenligne intervaller
        int number = int.Parse(PostalCode);

        if (number < 3000) return "Hovedstaden";
        if (number < 3700) return "Nordsjælland";
        if (number < 3800) return "Bornholm";
        if (number < 3900) return "Færøerne";
        if (number < 4000) return "Grønland";
        if (number < 5000) return "Sjælland";
        if (number < 6000) return "Fyn";
        if (number < 7000) return "Sydjylland";
        if (number < 8000) return "Midtjylland";
        if (number < 9000) return "Østjylland";

        return "Nordjylland";
    }
}