using MongoDB.Bson.Serialization.Attributes;

namespace Core;

//klassen repræsenterer en emailnotifikation i forbindelse med en statusændring på en mødeforespørgsel og har ansvar for at strukturere oplysninger om modtageren, mailens indhold, afsendelsestidspunkt og status

public class EmailNotification
{
    //modtager af mailen
    [BsonElement("RecipientEmail")]
    public string RecipientEmail { get; set; } = "";
    
    //afsender af mailen
    [BsonElement("DispatchedEmail")]
    public string DispatchedEmail { get; set; } = "";

    //hvornår mailen er sendt
    [BsonElement("SentAt")]
    public DateTime? SentAt { get; set; }

    //mailens status
    [BsonElement("Status")]
    public string Status { get; set; } = "";
    
}