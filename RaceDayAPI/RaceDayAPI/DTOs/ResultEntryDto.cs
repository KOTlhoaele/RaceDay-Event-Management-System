namespace RaceDayAPI.DTOs 
{

    //This is for viewing the results
    public class ResultEntryDto
    {
        public int ParticipantId { get; set; }
        public string? ParticipantName { get; set; }
        public string? FinishTime { get; set; }
        public int Position { get; set; }
    }
}