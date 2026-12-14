using MongoDB.Bson;// Giver adgang til MongoDB's BSON-datatyper, eks ObjectId
using System.Text.Json;//Gør det muligt at omdanne JSON-data til C#-objekter og omvendt
using Core; // Giver adgang til vores domæneklasser fra Core

namespace Backend.Repositories;

public class PostalCodeRepositoryMemory : IPostalCodeRepository
{
    //instansvariabel som gemmer Postnumrerne i hukommelsen i stedet for en database
    private readonly List<PostalCodeArea> postalCodeAreas;

    //lock-object der beskytter adgangen til listen ved samtidige forespørgsler
    private readonly object lockObject = new object();

    /*Initialisering af repositoriet og indlæsning af testdata*/
    public PostalCodeRepositoryMemory()
    {
        //læser json filen med postnummerområder
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "postalcodes.json"));
        
        //En liste af PostalCodeArea-objekter, hvis resultatet er null oprettes en tom liste
        postalCodeAreas = JsonSerializer.Deserialize<List<PostalCodeArea>>(json) ?? new List<PostalCodeArea>();
    }
    
    
    
    /*Henter et postnummerområde ud fra områdets Id Modtager postalCodeAreaId som parameter*/    
    public PostalCodeArea? GetById(string postalCodeAreaId) 
    {
        lock (lockObject)
        {
            //returnere det første postalcodearea objekt hvis id matcher det medsendte id
            return postalCodeAreas.FirstOrDefault(p => p.PostalCodeArea_Id == postalCodeAreaId); 
        } 
    }

   
    
    /*Henter et postnummerområde ud fra den potentielle kundes postnummer - Modtager postalCode som parameter*/    
    public PostalCodeArea? GetByPostalCode(string postalCode)
    {
        lock (lockObject)
        {
            //returnere det første postalcodearea objekt hvis postnummer matcher det medsendte postnummer
            return postalCodeAreas.FirstOrDefault(p => p.PostalCode == postalCode);
        }
    }
    
    
    
    /*Henter alle postnummerområder*/
    public List<PostalCodeArea> GetAllPostalCodeAreas()
    {
        lock (lockObject)
        {
            //Returnerer en kopi af listen, så den oprindelige liste ikke udleveres direkte
            return postalCodeAreas.ToList();
        }
    } 
    
    
    
    /* Opretter et nyt postnummerområde */
    public PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        lock (lockObject)
        {
            // Genererer et unikt Id til postnummerområdet
            postalCodeArea.PostalCodeArea_Id = ObjectId.GenerateNewId().ToString();

            // Tilføjer postnummerområdet til listen
            postalCodeAreas.Add(postalCodeArea);

            // Returnerer det oprettede postnummerområde
            return postalCodeArea;
        }
    }
    
    
    
    /*Tildeler et postnummerområde til en sælger - eller fjerner tildelingen hvis salespersonid er null*/
    public bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId)
    {
        lock (lockObject)
        {
            //henter postnummerområdet udfra id
            PostalCodeArea? postalCodeArea = GetById(postalCodeAreaId);

            //kontrollere om postnummerområdet eksistere
            if (postalCodeArea == null)
            {
                return false;
            }
            
            //sætter det medsendte salespersonid eller null til at være det nye salesperson id på postalcodearea objektet
            postalCodeArea.SalesPerson_Id = salesPersonId;
        
            return true;
        }
    }

    
    
    /*Frigiver alle postnummerområder tilknyttet en sælger */
    public void RemovePostalCodesBySalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            // Fjerner tilknytningen til sælgeren for hvert postnummerområde som tilhøre den givne sælger fra parameteren
            foreach (PostalCodeArea area in  postalCodeAreas.Where(p => p.SalesPerson_Id == salesPersonId))
            {
                area.SalesPerson_Id = null;
            }
        }
    }
    

    
    /* Sletter et postnummerområde */
    public bool DeletePostalCodeArea(string postalCodeAreaId)
    {
        lock (lockObject)
        {
            // Henter postnummerområdet ud fra Id
            PostalCodeArea? postalCodeArea = GetById(postalCodeAreaId);

            // Kontrollerer om postnummerområdet eksisterer
            if (postalCodeArea == null)
            {
                return false;
            }

            // Sletter postnummerområdet fra listen
            return postalCodeAreas.Remove(postalCodeArea);
        }
    }
}