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
            return postalCodeAreas.FirstOrDefault(p => p.PostalCodeArea_Id == postalCodeAreaId); 
        } 
    }

   
    
    /*Henter et postnummerområde ud fra den potentielle kundes postnummer - Modtager postalCode som parameter*/    
    public PostalCodeArea? GetByPostalCode(string postalCode)
    {
        lock (lockObject)
        {
            return postalCodeAreas.FirstOrDefault(p => p.PostalCode == postalCode);
        }
    }
    
    
    /*Henter alle postnummerområder*/
    public List<PostalCodeArea> GetAllPostalCodeAreas()
    {
        lock (lockObject)
        {
            return postalCodeAreas.ToList();
        }
    } 
    
    
    
    /*Henter alle postnummerområder der er tildelt en bestemt sælger*/
    public List<PostalCodeArea> GetPostalCodeBySalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            return postalCodeAreas.Where(s => s.SalesPerson_Id == salesPersonId).ToList();
        }
    } 
    
    
    
    /* Opretter et nyt postnummerområde */
    public PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        lock (lockObject)
        {
            // Genererer et unikt ID til postnummerområdet
            postalCodeArea.PostalCodeArea_Id = ObjectId.GenerateNewId().ToString();

            // Tilføjer postnummerområdet til listen
            postalCodeAreas.Add(postalCodeArea);

            // Returnerer det oprettede postnummerområde
            return postalCodeArea;
        }
    }
    
    
    
    /*Tildeler eller fjerner et postnummerområde til en sælger - er salespersonid null fjernes referencen på postalcode*/
    public bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId)
    {
        lock (lockObject)
        {
            PostalCodeArea? postalCodeArea = GetById(postalCodeAreaId);

            if (postalCodeArea == null)
            {
                return false;
            }
        
            postalCodeArea.SalesPerson_Id = salesPersonId;
        
            return true;
        }
    }

    
    /*Frigiver alle postnummerområder tilknyttet en sælger */
    public void RemovePostalCodesBySalesPerson(string salesPersonId)
    {
        lock (lockObject)
        {
            //Finder alle postnummerområder tilknyttet sælgeren vha LINQ og et lambda expression
            List<PostalCodeArea> salesPersonAreas = postalCodeAreas
                .Where(p => p.SalesPerson_Id == salesPersonId)
                .ToList();

            // Fjerner tilknytningen til sælgeren for hvert postnummerområde
            foreach (PostalCodeArea area in salesPersonAreas)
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
            // Henter postnummerområdet ud fra ID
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