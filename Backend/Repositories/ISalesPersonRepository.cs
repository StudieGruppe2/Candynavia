using Core; // Giver adgang til modelklasserne

namespace Backend.Repositories;

// Interfacet fungerer som en kontrakt, der bestemmer hvilke metoder mongoDB og Memory skal have
public interface ISalesPersonRepository
{
    //Henter en sælger udfra id
 
    SalesPerson? GetSalesPersonById(string salesPersonId);
   
    SalesPerson? GetByEmail(string email);
    
    /*henter alle sælgere*/
    List<SalesPerson> GetAllSalesPersons();

    /*opretter en ny sælger*/
    SalesPerson CreateSalesPerson(SalesPerson salesPerson);
    
    /*opdatere en sælgers oplysninger*/
    bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson);
    
    /*sletter en sælger*/
    bool DeleteSalesPerson(string salesPersonId);
}