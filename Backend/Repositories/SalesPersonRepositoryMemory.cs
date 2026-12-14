using System.Text.Json;
using Core;
using MongoDB.Bson;

namespace Backend.Repositories;

public class SalesPersonRepositoryMemory : ISalesPersonRepository
{
    //Gemmer sælgerne i hukommelsen i stedet for i en database
    private readonly List<SalesPerson> salesPersons;

    //Lock-objekt der beskytter adgangen til listen ved samtidige forespørgsler
    private readonly object lockObject = new object();


    /*Initialisering af repositoriet og indlæsning af testdata*/
    public SalesPersonRepositoryMemory()
    {
        //Læser testdata fra Data/salespersons.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "salespersons.json"));

        // Omdanner JSON-data til en liste af SalesPerson-objekter - Hvis resultatet er null, oprettes en tom liste
        salesPersons = JsonSerializer.Deserialize<List<SalesPerson>>(json) ?? new List<SalesPerson>();
    }


    /*Henter en sælger ud fra Id*/
    public SalesPerson? GetSalesPersonById(string salesPersonId)
    {
        lock (lockObject)
        {
            //Returnerer det første objekt, hvor SalesPerson_Id matcher det modtagne Id, eller null, hvis objektet ikke findes
            return salesPersons.FirstOrDefault(s => s.SalesPerson_Id == salesPersonId);
        }
    }


    /*Henter en sælger ud fra e-mail*/
    public SalesPerson? GetByEmail(string email)
    {
        lock (lockObject)
        {
            //Returnerer det første objekt hvor Email matcher den modtagne e-mail eller null hvis objektet ikke findes
            return salesPersons.FirstOrDefault(s => s.Email == email);
        }
    }


    /* Henter alle sælgere */
    public List<SalesPerson> GetAllSalesPersons()
    {
        lock (lockObject)
        {
            //Returnerer en ny liste med alle sælgere så den oprindelige liste ikke returneres direkte
            return salesPersons.ToList();
        }
    }


    /*Opretter en ny sælger*/
    public SalesPerson CreateSalesPerson(SalesPerson salesPerson)
    {
        lock (lockObject)
        {
            //Genererer et nyt ObjectId og konverterer det til en string, så et eventuelt Id fra frontend ikke anvendes
            salesPerson.SalesPerson_Id = ObjectId.GenerateNewId().ToString();

            //tilføjer objektet til listen i hukommelsen
            salesPersons.Add(salesPerson);

            //returnerer det oprettede objekt
            return salesPerson;
        }
    }


    /* Opdaterer en sælgers oplysninger */
    public bool UpdateSalesPerson(string salesPersonId, SalesPerson salesPerson)
    {
        lock (lockObject)
        {
            // Henter den eksisterende sælger ud fra Id
            SalesPerson? existingSalesPerson = GetSalesPersonById(salesPersonId);

            // Kontrollerer, om sælgeren eksisterer
            if (existingSalesPerson == null)
            {
                return false;
            }

            // Opdaterer kun de felter, administratoren kan redigere
            // Stilling og adgangskode opdateres ikke, da de kun kan angives ved oprettelse (se SalesPersonWindow)
            existingSalesPerson.Name = salesPerson.Name;
            existingSalesPerson.Name = salesPerson.Name;
            existingSalesPerson.Email = salesPerson.Email;
            existingSalesPerson.Phone = salesPerson.Phone;
            existingSalesPerson.Region = salesPerson.Region;

            // Returnerer true, da sælgerens oplysninger er opdateret
            return true;
        }
    }


    /*Sletter en sælger*/
    public bool DeleteSalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            // Henter sælgeren ud fra Id
            SalesPerson? salesPerson = GetSalesPersonById(salesPersonId);

            // Kontrollere om sælgeren eksisterer
            if (salesPerson == null)
            {
                return false;
            }

            //Sletter objektet fra listen
            //Returnerer true, hvis objektet blev fjernet ellers false
            return salesPersons.Remove(salesPerson);
        }
    }
}