using MongoDB.Bson.Serialization.Attributes;

namespace Core;

//klassen repræsenterer en emailnotifikation i forbindelse med en status- eller tidsændring på en mødeforespørgsel
//og har ansvar for at strukturere oplysninger om modtageren, mailens indhold, afsendelsestidspunkt og status

public class EmailNotification
{
    //EmailNotification har ikke et selvstændigt Id, da det gemmes som et embedded document i MeetingRequest
    
    //modtager af mailen
    [BsonElement("RecipientEmail")]
    public string RecipientEmail { get; set; } = "";
    
    //mailens tekstindhold som bygges i emailservice
    [BsonElement("DispatchedEmail")]
    public string DispatchedEmail { get; set; } = "";

    //hvornår mailen er sendt
    [BsonElement("SentAt")]
    public DateTime? SentAt { get; set; }
    
    // Mulige statusser:
    // Sent (mailen er sendt)
    // Failed (mailen kunne ikke genereres)
    [BsonElement("Status")]
    public string Status { get; set; } = "";
    
}