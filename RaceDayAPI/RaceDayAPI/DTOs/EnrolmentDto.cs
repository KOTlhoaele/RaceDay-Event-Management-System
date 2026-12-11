using System.ComponentModel.DataAnnotations;

namespace RaceDayAPI.DTOs
{
    //This is for entering a race
    public class EnrolmentDto
    {
        [Required]
        public int CategoryID { get; set; }
    }
}