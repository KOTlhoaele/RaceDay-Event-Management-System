namespace RaceDay.Web.Models
{
    public class EnrolmentModel
    {
        public int RegistrationId { get; set; }
        public int ParticipantId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ParticipantName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Status { get; set; } = "Confirmed";
    }
}
