using Core;

namespace Backend.Services;

public class EmailService
{
    public EmailNotification SendStatusNotification(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot, string notificationType)
    {
        EmailNotification notification = new EmailNotification();

        // Angiver modtagerens email
        notification.RecipientEmail = meetingRequest.Customer.Email;

        // Kontrollerer, hvilken type mail der skal genereres
        switch (notificationType)
        {
            case "Accepted": notification.DispatchedEmail = BuildApprovedMail(meetingRequest, salesPerson, timeSlot);
                break;

            case "Rejected": notification.DispatchedEmail = BuildRejectedMail(meetingRequest, salesPerson);
                break;

            case "Cancelled": notification.DispatchedEmail = BuildCancelledMail(meetingRequest, salesPerson);
                break;

            case "Rescheduled": notification.DispatchedEmail = BuildNewDateMail(meetingRequest, salesPerson, timeSlot);
                break;

            default: notification.Status = "Failed"; 
                return notification;
        }

        // Simulerer afsendelsen af mailen
        Console.WriteLine("Email notification simulated");

        notification.Status = "Sent";
        notification.SentAt = DateTime.UtcNow;

        return notification;
    }


    /*Genererer mail ved accepteret mødeforespørgsel*/
    private string BuildApprovedMail(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot)
    {
        return $"Hej {meetingRequest.Customer.Name}. " +
               $"Din mødeforespørgsel er blevet accepteret. " +
               $"Dit møde med {salesPerson.Name} afholdes " +
               $"{timeSlot.StartTime:dd-MM-yyyy HH:mm} UTC.";
    }


    /*Genererer mail ved afvist mødeforespørgsel*/
    private string BuildRejectedMail(MeetingRequest meetingRequest, SalesPerson salesPerson)
    {
        return $"Hej {meetingRequest.Customer.Name}. " +
               $"Din mødeforespørgsel er blevet afvist af " +
               $"{salesPerson.Name}.";
    }


    /*Genererer mail ved aflyst møde*/
    private string BuildCancelledMail(MeetingRequest meetingRequest, SalesPerson salesPerson)
    {
        return $"Hej {meetingRequest.Customer.Name}. " +
               $"Dit aftalte møde med {salesPerson.Name} er blevet aflyst.";
    }


    /*Genererer mail ved ændring af mødetidspunkt*/
    private string BuildNewDateMail(MeetingRequest meetingRequest, SalesPerson salesPerson, TimeSlot timeSlot)
    {
        return $"Hej {meetingRequest.Customer.Name}. " +
               $"Dit møde med {salesPerson.Name} er blevet rykket til " +
               $"{timeSlot.StartTime:dd-MM-yyyy HH:mm} UTC.";
    }
}