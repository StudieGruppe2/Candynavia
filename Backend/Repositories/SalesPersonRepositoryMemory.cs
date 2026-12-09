using System.Text.Json;
using Core;
using MongoDB.Bson;

namespace Backend.Repositories;

public class SalesPersonRepositoryMemory : ISalesPersonRepository
{
    // Listen gemmer sælgerne i hukommelsen i stedet for en database
    private readonly List<SalesPerson> salesPersons;


    public SalesPersonRepositoryMemory()
    {
        // Læser testdata fra Data/salespersons.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "salespersons.json"));
        salesPersons = JsonSerializer.Deserialize<List<SalesPerson>>(json) ?? new List<SalesPerson>();
    }

    
    
    //Henter en sælger udfra id
    public SalesPerson? GetSalesPersonById(string salesPersonId)
    {
        return salesPersons.FirstOrDefault(s => s.SalesPerson_Id == salesPersonId);
    }

    
    
    /*finder sælger udfra email*/
    public SalesPerson? GetByEmail(string email)
    {
        return salesPersons.FirstOrDefault(s => s.Email == email);
    }

    

    /*henter alle sælgere*/
    public List<SalesPerson> GetAllSalesPersons()
    {
        return salesPersons;
    }



    /* Opretter en ny sælger */
    public SalesPerson CreateSalesPerson(SalesPerson salesPerson)
    {
        // Genererer et unikt ID til den nye sælger
        salesPerson.SalesPerson_Id = ObjectId.GenerateNewId().ToString();

        // Tilføjer sælgeren til listen i hukommelsen
        salesPersons.Add(salesPerson);

        // Returnerer den oprettede sælger
        return salesPerson;
    }



    /*Opdaterer en sælgers oplysninger*/
    public bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson)
    {
        SalesPerson? existingSalesPerson = GetSalesPersonById(salesPersonId);

        if (existingSalesPerson == null)
        {
            return false;
        }
        
        // Opdaterer den eksisterende sælger med de nye oplysninger
        existingSalesPerson.Name = salesPerson.Name;
        existingSalesPerson.Email = salesPerson.Email;
        existingSalesPerson.Phone = salesPerson.Phone;
        existingSalesPerson.Position = salesPerson.Position;
        existingSalesPerson.Password = salesPerson.Password;

        return true;
    }



    /*sletter en sælger*/
    public bool DeleteSalesPerson(string salesPersonId)
    {
        // Henter sælgeren ud fra Id
        SalesPerson? salesPerson = GetSalesPersonById(salesPersonId);

        // Kontrollerer om sælgeren eksisterer
        if (salesPerson == null)
        {
            return false;
        }

        // Sletter sælgeren fra listen
        return salesPersons.Remove(salesPerson);
    }
}