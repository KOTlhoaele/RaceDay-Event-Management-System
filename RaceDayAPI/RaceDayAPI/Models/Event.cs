using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RaceDayAPI.Models
{
    //This represents the Events table that is linked to Organisers
    public class Event
    {
        [Key]
        public int EventID { get; set; }

        [Required]
        public int OrganiserID { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(150)]
        public string Location { get; set; } = string.Empty;

        [JsonPropertyName("eventDate")]
        public DateTime EventDate { get; set; }

        public required string EventType { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Upcoming";

        [ForeignKey("OrganiserID")]
        public User Organiser { get; set; } = null!;

        //This property is to store the image path in the database table
        public string? BannerImageUrl { get; set; }

        //These are the navigation properties
        public ICollection<WeatherInfo> WeatherInfos { get; set; } = new List<WeatherInfo>();
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}