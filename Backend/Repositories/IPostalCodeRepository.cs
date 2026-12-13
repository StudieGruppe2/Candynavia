using Core;

namespace Backend.Repositories;

public interface IPostalCodeRepository
{
    //Henter et postnummerområde ud fra dets Id
    PostalCodeArea? GetById(string postalCodeAreaId);

    //Henter et postnummerområde ud fra selve postnummeret
    PostalCodeArea? GetByPostalCode(string postalCode);

    // Henter alle postnummerområder
    List<PostalCodeArea> GetAllPostalCodeAreas();
    
    // Opretter et nyt postnummerområde
    PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea);

    // Ændret fra postnummer til områdets ID
    bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId);

    void RemovePostalCodesBySalesPerson(string salesPersonId);

    // Ændret fra int til string
    bool DeletePostalCodeArea(string postalCodeAreaId);
}