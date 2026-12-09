using Core;

namespace Backend.Repositories;

public interface IPostalCodeRepository
{
    // Henter et postnummerområde ud fra ID
    PostalCodeArea? GetById(string postalCodeAreaId);

    // Behold denne til opslag på selve postnummeret
    PostalCodeArea? GetByPostalCode(string postalCode);

    // Henter alle postnummerområder
    List<PostalCodeArea> GetAllPostalCodeAreas();

    // Ændret fra int til string
    List<PostalCodeArea> GetPostalCodeBySalesPerson(string salesPersonId);

    // Opretter et nyt postnummerområde
    PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea);

    // Ændret fra postnummer til områdets ID
    bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string salesPersonId);

    // Ændret fra postnummer til områdets ID
    bool RemoveSalesPersonFromPostalCodeArea(string postalCodeAreaId,  string salesPersonId);
    
    // Ændret fra int til string
    bool DeletePostalCodeArea(string postalCodeAreaId);
}