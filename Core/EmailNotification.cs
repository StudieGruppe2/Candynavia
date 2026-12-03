using MongoDB.Bson.Serialization.Attributes;

namespace Core;

public class EmailNotification
{
    [BsonElement("RecipientEmail")]
    public string RecipientEmail { get; set; } = "";

    [BsonElement("DispatchedEmail")]
    public string DispatchedEmail { get; set; } = "";

    [BsonElement("SentAt")]
    public DateTime? SentAt { get; set; }

    [BsonElement("Status")]
    public string Status { get; set; } = "";
    
}