using System;
using System.ComponentModel.DataAnnotations;

namespace RaceDayAPI.DTOs
{
    //This is for logging or viewing race results
    public class ResultDto
    {
        [Required]
        public int RegistrationID { get; set; }

        public TimeSpan? FinishTime { get; set; }

        public int? OverallPosition { get; set; }

        public int? CategoryPosition { get; set; }
    }
}