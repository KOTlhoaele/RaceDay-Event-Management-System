using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RaceDayAPI.Models
{
    //This represents the Users table for Organisers and Participants
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = string.Empty; //This is the 'Organiser' or 'Participant'

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //These are the navigation properties
        public ICollection<Event> Events { get; set; } = new List<Event>();
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
//Reference List:

//Microsoft Learn. (2026) Overview of Entity Framework Core. 
//[Online]. Available at: https://learn.microsoft.com/en-us/ef/core/ [Accessed: 14 October 2026]

//Microsoft Learn. (2026) Tutorial: Get started with EF Core in an ASP.NET Core Web API. 
//[Online]. Available at: https://learn.microsoft.com/en-us/ef/core/get-started/aspnetcore/new-db [Accessed: 14 October 2026]

