namespace RaceDay.Web.Models
{
    //This model represents the event enrolment action
    public class EnrolmentRequestModel
    {
        public int EventId { get; set; }
        public int CategoryId { get; set; }
        public string ParticipantEmail { get; set; } = string.Empty;
    }

    //This model is for the participant's personal race history results
    public class ParticipantResultViewModel
    {
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public TimeSpan FinishTime { get; set; }
        public int FinishingPosition { get; set; }
        public int TotalFinishers { get; set; }
        public int TotalParticipants { get; set; }
    }

    //This model is for the participant profile management
    public class ParticipantProfileViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IFormFile? ProfilePicture { get; set; }
        public string? ProfilePictureUrl { get; set; }
    }
}