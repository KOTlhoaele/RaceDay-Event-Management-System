namespace RaceDay.Web.Models
{

    //This model is for displaying the results
    public class ResultEntryModel
    {
        public int Id { get; set; }
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public TimeSpan? FinishTime { get; set; }
        public int Position { get; set; }
        public int TotalFinishers { get; set; }
    }
}
