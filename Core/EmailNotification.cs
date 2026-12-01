
using System.Net;

namespace Core;


public class EmailNotification
{
    public string RecepientEmail {get; set;} = "";
    public string DispatchedEmail {get; set;} = "";
    public DateTime? SentAt {get; set;}

    public string Status {get; set;} = "";
}