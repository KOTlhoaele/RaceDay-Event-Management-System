using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace RaceDay.Web.Models
{
    //This model is to represent an event
    public class EventModel
    {
        [JsonPropertyName("eventId")]
        public int EventId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("distance")]
        public double Distance { get; set; }

        [JsonPropertyName("eventType")]
        public string EventType { get; set; } = string.Empty;

        [JsonPropertyName("bannerImageUrl")]
        public string? BannerImageUrl { get; set; }

        [JsonPropertyName("totalEnrolments")]
        public int TotalEnrolments { get; set; }

        public IFormFile? BannerImage { get; set; }
    }

    //This model is for managing event categories like distance groups
    public class CategoryViewModel
    {
        [JsonPropertyName("categoryId")]
        public int Id { get; set; }

        [JsonPropertyName("eventId")]
        public int EventId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("distanceKm")]
        public decimal DistanceKm { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("maxParticipants")]
        public int MaxParticipants { get; set; }
    }

    //This model is for viewing participant enrolments
    public class EnrolmentViewModel
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Status { get; set; } = "Confirmed";
    }

    //This model is for capturing the finish times and positions
    public class ResultEntryViewModel
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public string? FinishTime { get; set; }
        public int? Position { get; set; }
    }
}

//Reference List:

//Microsoft, (2026). File uploads in ASP.NET Core MVC. Microsoft Learn.
//[Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads [Accessed 30 October 2026]