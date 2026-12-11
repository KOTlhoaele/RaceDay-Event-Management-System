using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDayAPI.Models
{
    //This represents the weather forecasts that are linked to events
    public class WeatherInfo
    {
        [Key]
        public int WeatherID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        public DateTime ForecastDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TemperatureCelsius { get; set; }

        [Required]
        [MaxLength(100)]
        public string ConditionDescription { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal WindSpeedKm { get; set; }

        [ForeignKey("EventID")]
        public Event Event { get; set; } = null!;
    }
}