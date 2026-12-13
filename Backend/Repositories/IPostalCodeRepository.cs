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
    
    // Tildeler et postnummerområde til en sælger - eller fjerner tildelingen, hvis salesPersonId er null
    // Returnerer true ved succes og ellers false
    bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId);
    
    // Fjerner sælgeren fra alle postnummerområder, der er tildelt sælgeren (bruges når en sælger slettes)
    void RemovePostalCodesBySalesPerson(string salesPersonId);
    
    // Sletter et postnummerområde ud fra ID - returnerer true ved succes og ellers false
    // Ændret fra int til string
    bool DeletePostalCodeArea(string postalCodeAreaId);
}