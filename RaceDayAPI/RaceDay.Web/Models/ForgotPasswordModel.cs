using System.ComponentModel.DataAnnotations;

namespace RaceDay.Web.Models
{
    //This model is for when you forget your password
    public class ForgotPasswordModel
    {
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;
    }
}