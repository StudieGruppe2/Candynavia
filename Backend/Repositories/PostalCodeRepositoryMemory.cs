using System.Text.Json;
using Core;
using MongoDB.Bson;

namespace Backend.Repositories;

public class PostalCodeRepositoryMemory : IPostalCodeRepository
{
    // Listen gemmer Postnumrerne i hukommelsen i stedet for en database
    private List<PostalCodeArea> postalCodeAreas;

    public PostalCodeRepositoryMemory()
    {
        // Læser testdata fra Data/postalcodes.json
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "postalcodes.json"));
        postalCodeAreas = JsonSerializer.Deserialize<List<PostalCodeArea>>(json) ?? new List<PostalCodeArea>();
    }
    
    
    
    /* Finder et specifikt postnummerområde ud fra ID */
    public PostalCodeArea? GetById(string postalCodeAreaId)
    {
        return postalCodeAreas.FirstOrDefault(p => p.PostalCodeArea_Id == postalCodeAreaId);
    }

   
    
    /*henter et specifikt postnummer*/
    public PostalCodeArea? GetByPostalCode(string postalCode)
    {
        return postalCodeAreas.FirstOrDefault(p => p.PostalCode == postalCode);
    }
    
    
    /*Henter alle postnummerområder*/
    public List<PostalCodeArea> GetAllPostalCodeAreas()
    {
        return postalCodeAreas;
    } 
    
    
    
    /*Henter alle postnummerområder, der er tildelt en bestemt sælger*/
    public List<PostalCodeArea> GetPostalCodeBySalesPerson(string salesPersonId)
    {
        return postalCodeAreas.Where(s => s.SalesPerson_Id == salesPersonId).ToList();
    } 
    
    
    
    /* Opretter et nyt postnummerområde */
    public PostalCodeArea CreatePostalCodeArea(PostalCodeArea postalCodeArea)
    {
        // Genererer et unikt ID til postnummerområdet
        postalCodeArea.PostalCodeArea_Id = ObjectId.GenerateNewId().ToString();

        // Tilføjer postnummerområdet til listen
        postalCodeAreas.Add(postalCodeArea);

        // Returnerer det oprettede postnummerområde
        return postalCodeArea;
    }
    
    
    
    /*Tildeler eller fjerner et postnummerområde til en sælger - er salespersonid null fjernes referencen på postalcode*/
    public bool SetSalesPersonsPostalCodeArea(string postalCodeAreaId, string? salesPersonId)
    {
        PostalCodeArea? postalCodeArea = GetById(postalCodeAreaId);

        if (postalCodeArea == null)
        {
            return false;
        }
        
        postalCodeArea.SalesPerson_Id = salesPersonId;
        
        return true;
    }

    

    /* Sletter et postnummerområde */
    public bool DeletePostalCodeArea(string postalCodeAreaId)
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