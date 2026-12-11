using System.ComponentModel.DataAnnotations;

namespace RaceDayAPI.DTOs
{
    //This is for creating event categories
    public class CategoryDto
    {
        [Required]
        public int EventID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public decimal DistanceKm { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int MaxParticipants { get; set; }
    }

}