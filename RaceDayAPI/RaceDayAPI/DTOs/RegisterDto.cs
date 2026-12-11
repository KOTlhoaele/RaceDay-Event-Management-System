using System.ComponentModel.DataAnnotations;

namespace RaceDayAPI.DTOs
{
    // This is the section for user registration data
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty; // This must be 'Organiser' or 'Participant'
    }
}