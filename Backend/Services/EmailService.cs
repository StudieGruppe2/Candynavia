using Core;

namespace Backend.Services;

// Genererer og simulerer mailnotifikationer til kunden ved ændringer
// af mødeforespørgsler, så mailhåndteringen adskilles fra controllerens logik
public class EmailService
{
    /* Genererer og simulerer afsendelsen af en mailnotifikation */
// Bruges i MeetingRequestController gennem SendAndSaveNotification
    public EmailNotification SendStatusNotification(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot, string notificationType)
    {
        // Opretter et nyt EmailNotification-objekt
        EmailNotification notification = new EmailNotification();
    
        // Angiver kundens e-mail som modtager
        notification.RecipientEmail = meetingRequest.Customer.Email;
    
        // Vælger mailens indhold ud fra den modtagne notifikationstype
        switch (notificationType)
        {
            case "Accepted":
                notification.DispatchedEmail = BuildApprovedMail(meetingRequest, salesPerson, timeSlot);
                break;
    
            case "Rejected":
                notification.DispatchedEmail = BuildRejectedMail(meetingRequest, salesPerson);
                break;
    
            case "Cancelled":
                notification.DispatchedEmail = BuildCancelledMail(meetingRequest, salesPerson);
                break;
    
            case "Rescheduled":
                notification.DispatchedEmail = BuildNewDateMail(meetingRequest, salesPerson, timeSlot);
                break;
    
            default:
                // Registrerer mislykket mailhåndtering ved en ukendt notifikationstype
                notification.Status = "Failed";
                return notification;
        }
    
        // Registrerer den simulerede mailafsendelse og tidspunktet i UTC
        notification.Status = "Sent";
        notification.SentAt = DateTime.UtcNow;
    
        // Viser den simulerede mail i backend-terminalen
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("SIMULERET MAILAFSENDELSE");
        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Modtager: {notification.RecipientEmail}");
        Console.WriteLine($"Type: {notificationType}");
        Console.WriteLine($"Status: {notification.Status}");
        Console.WriteLine($"Sendt: {notification.SentAt}");
        Console.WriteLine();
        Console.WriteLine(notification.DispatchedEmail);
        Console.WriteLine("-----------------------------------");
    
        // Returnerer mailnotifikationen, så den kan gemmes i mailhistorikken
        return notification;
    }


        /* Genererer mail ved accepteret mødeforespørgsel */
        private string BuildApprovedMail(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot)
        {
            return $"Hej {meetingRequest.Customer.Name},\n\n" +
                "Din mødeforespørgsel er blevet accepteret.\n\n" +
                $"Dit møde med {salesPerson.Name} afholdes " +
                $"{timeSlot.StartTime:dd-MM-yyyy HH:mm} UTC.\n\n" +
                "Hvis du ønsker at aflyse eller ændre dit møde, " +
                $"bedes du kontakte {salesPerson.Name} " +
                $"telefonisk på {salesPerson.Phone}.\n\n" +
                "Vi ser frem til at møde dig.\n\n" +
                "Med venlig hilsen\n" +
                $"{salesPerson.Name}\n" +
                "Candynavia";
        }


        /* Genererer mail ved afvist mødeforespørgsel */
        private string BuildRejectedMail(MeetingRequest meetingRequest, SalesPerson salesPerson)
        {
            return $"Hej {meetingRequest.Customer.Name},\n\n" +
                $"Din mødeforespørgsel er desværre blevet afvist af {salesPerson.Name}.\n\n" +
                "Med venlig hilsen\n" +
                $"{salesPerson.Name}\n" +
                "Candynavia";
        }


        /* Genererer mail ved aflyst møde */
        private string BuildCancelledMail(MeetingRequest meetingRequest, SalesPerson salesPerson)
        {
            return $"Hej {meetingRequest.Customer.Name},\n\n" +
                $"Dit aftalte møde med {salesPerson.Name} er blevet aflyst.\n\n" +
                "Med venlig hilsen\n" +
                $"{salesPerson.Name}\n" +
                "Candynavia";
        }


        /* Genererer mail ved ændring af mødetidspunkt */
        private string BuildNewDateMail(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot)
        {
            return $"Hej {meetingRequest.Customer.Name},\n\n" +
                $"Dit møde med {salesPerson.Name} er blevet flyttet til " +
                $"{timeSlot.StartTime:dd-MM-yyyy HH:mm} UTC.\n\n" +
                "Med venlig hilsen\n" +
                $"{salesPerson.Name}\n" +
                "Candynavia";
        }
}