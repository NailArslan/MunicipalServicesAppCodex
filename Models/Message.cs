namespace MunicipalServicesApp.Models
{
    public class Message
    {
        public string IssueId { get; set; }
        public string Sender { get; set; }   // "User" or "Employee"
        public string Text { get; set; }
        public System.DateTime SentAt { get; set; }
    }
}
