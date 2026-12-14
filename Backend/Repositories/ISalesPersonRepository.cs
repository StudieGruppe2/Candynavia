using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;

// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder mongoDB og Memory skal have
public interface ISalesPersonRepository
{
    // Henter en sælger udfra id - retunere null, hvis sælgeren ikke findes
    SalesPerson? GetSalesPersonById(string salesPersonId);

    // Henter en sælger ud fra email - bruges ved login og til at undgå dubletter + retunere null, hvis sælgeren ikke findes
    SalesPerson? GetByEmail(string email);
    
    // Henter alle sælgere - retunere en liste, som kan være tom
    List<SalesPerson> GetAllSalesPersons();

    // Opretter en ny sælger og returnere den oprettede sælger med sit nye Id.
    SalesPerson CreateSalesPerson(SalesPerson salesPerson);
    
    // Opdatere en sælgers navn, email, telefon og landsdel og retunere true, hvis sælgeren bliver fundet
    bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson);
    
    // Sletter en sælger - retunere true, hvis sælgeren blev slettet
    bool DeleteSalesPerson(string salesPersonId);
}