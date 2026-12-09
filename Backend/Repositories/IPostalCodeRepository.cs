using Core;

namespace Backend.Repositories;

// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder mongoDB og Memory skal have
public interface IPostalCodeRepository
{
    
    //Henter et specifikt postnummer og returnere null hvis postnummeret ikke findes eller et objekt af postcodearea
    PostalCodeArea? GetByPostalCode(string postalCode);
    
    //Henter alle postnummerområder
    List<PostalCodeArea> GetAllPostalCodeAreas();

    //Henter alle postnummerområder, der er tildelt en bestemt sælger - listen kan være tom
    List<PostalCodeArea> GetPostalCodeBySalesPerson(int salesPersonId);

    //Opretter et nyt postnummerområde og returnerer det med sit nye id
    PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea);
   
    //Tildeler et postnummerområde til en sælger - null fjerner tildelingen
    //Returnerer true hvis postnummerområdet blev fundet og opdateret
    bool SetSalesPersonsPostalCodeArea(int PostalCodeAreaId, int? salesPersonId);

    //Sletter et postnummerområde - returnerer true hvis det blev slettet
    bool DeletePostalCodeArea(int PostalCodeAreaId);
}