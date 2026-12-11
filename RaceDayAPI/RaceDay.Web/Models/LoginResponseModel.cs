namespace RaceDay.Web.Models
{
    //This model communicates with the login model they work hand in hand
    public class LoginResponseModel
    {
        public string Message { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}