using Microsoft.AspNetCore.Http;

namespace RaceDayAPI.DTOs
{
    //This is for creating an event
    public class EventDto
    {
        public required string Name { get; set; } 
        public required string Description { get; set; }
        public required string Location { get; set; }
        public DateTime EventDate { get; set; }
        public required string EventType { get; set; }
        public required string Status { get; set; }
        public IFormFile? BannerImage { get; set; }
    }
}