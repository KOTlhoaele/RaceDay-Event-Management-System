using System.ComponentModel.DataAnnotations;

namespace RaceDayAPI.DTOs
{
    //This is for viewing and updating the user profile details
    public class UserProfileDto
    {
        public int UserID { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}