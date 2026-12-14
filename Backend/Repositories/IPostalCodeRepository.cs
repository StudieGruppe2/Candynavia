using Core;

namespace Backend.Repositories;
// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder PostalCodeReposityMongoDB og PostalCodeReposityMemory skal have

public interface IPostalCodeRepository
{
    //Henter et postnummerområde ud fra dets Id
    PostalCodeArea? GetById(string postalCodeAreaId);

    //Henter et postnummerområde objekt ud fra selve postnummeret
    PostalCodeArea? GetByPostalCode(string postalCode);

    // Henter alle postnummerområder
    List<PostalCodeArea> GetAllPostalCodeAreas();
    
    // Opretter et nyt postnummerområde objekt
    PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea);
    
    // Tildeler et postnummerområde til en sælger - eller fjerner tildelingen, hvis salesPersonId er null
    bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId);
    
    // Fjerner sælgeren fra alle postnummerområder, der er tildelt sælgeren (bruges når en sælger slettes)
    void RemovePostalCodesBySalesPerson(string salesPersonId);
    
    // Sletter et postnummerområde ud fra Id
    bool DeletePostalCodeArea(string postalCodeAreaId);
}