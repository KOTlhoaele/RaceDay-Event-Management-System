using System.ComponentModel.DataAnnotations;

namespace RaceDay.API.DTOs
{
    //This is for resetting the password
    public class ResetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string NewPassword { get; set; } = string.Empty;
    }
}