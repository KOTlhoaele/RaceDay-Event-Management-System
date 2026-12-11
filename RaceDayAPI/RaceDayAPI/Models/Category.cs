using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDayAPI.Models
{
    //This represents the race categories like for example 10km Trail, Full Marathon
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal DistanceKm { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Required]
        public int MaxParticipants { get; set; }

        [ForeignKey("EventID")]
        public Event Event { get; set; } = null!;

        //These are the navigation properties
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}