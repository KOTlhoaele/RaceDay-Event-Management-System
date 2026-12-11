using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDayAPI.Models
{
    //This represents the participant event entries
    public class Registration
    {
        [Key]
        public int RegistrationID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public int CategoryID { get; set; }

        [Required]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [Required]
        public int RaceNumber { get; set; }

        [ForeignKey("UserID")]
        public User User { get; set; } = null!;

        [ForeignKey("CategoryID")]
        public Category Category { get; set; } = null!;

        //These are the navigation properties
        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}