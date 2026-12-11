using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDayAPI.Models
{
    //This represents the race's finishing positions and times
    public class Result
    {
        [Key]
        public int ResultID { get; set; }

        [Required]
        public int RegistrationID { get; set; }

        public TimeSpan? FinishTime { get; set; }

        public int? OverallPosition { get; set; }

        public int? CategoryPosition { get; set; }

        [ForeignKey("RegistrationID")]
        public Registration Registration { get; set; } = null!;
    }
}