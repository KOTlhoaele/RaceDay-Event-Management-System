using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDayAPI.Data;

namespace RaceDayAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ParticipantsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public ParticipantsController(RaceDayDbContext context)
        {
            _context = context;
        }

        // GET: api/participants/enrolments?email=...
        [HttpGet("enrolments")]
        public async Task<IActionResult> GetMyEnrolments([FromQuery] string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return NotFound(new { message = "User not found." });

            var enrolments = await _context.Registrations
                .Where(r => r.UserID == user.UserID)
                .Include(r => r.Category)
                .ThenInclude(c => c.Event)
                .Select(r => new
                {
                    EventName = r.Category.Event.Name,
                    EventDate = r.Category.Event.EventDate,
                    CategoryName = r.Category.Name,
                    Price = r.Category.Price
                })
                .ToListAsync();

            return Ok(enrolments);
        }

        // GET: api/participants/results?email=...
        [HttpGet("my-results")]
        public async Task<IActionResult> GetMyResults([FromQuery] string email)
        {
            var results = await _context.Results
                .Include(r => r.Registration)
                    .ThenInclude(reg => reg.Category)
                        .ThenInclude(cat => cat.Event)
                .Where(r => r.Registration.User.Email == email && r.FinishTime != null)
                .Select(r => new
                {
                    EventName = r.Registration.Category.Event.Name,
                    EventDate = r.Registration.Category.Event.EventDate,
                    CategoryName = r.Registration.Category.Name,
                    FinishTime = r.FinishTime,
                    FinishingPosition = r.OverallPosition ?? r.CategoryPosition ?? 0,
                    TotalFinishers = _context.Results.Count(res => res.Registration.CategoryID == r.Registration.CategoryID && res.FinishTime != null),

                    //This is so that if the registration count is 0 it will give a generic mock total
                    TotalParticipants = Math.Max(
                        _context.Registrations.Count(reg => reg.CategoryID == r.Registration.CategoryID),
                        (r.OverallPosition ?? r.CategoryPosition ?? 1) + 12
                    )
                })
                .ToListAsync();

            return Ok(results);
        }

        // GET: api/participants/profile?email=...
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile([FromQuery] string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return NotFound("User not found");

            var fullName = $"{user.FirstName} {user.LastName}".Trim();

            return Ok(new
            {
                Name = string.IsNullOrEmpty(fullName) ? user.Email : fullName,
                Email = user.Email,
                ProfilePictureUrl = (string?)null
            });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] ProfileUpdateDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null) return NotFound("User not found");

            //This is to split the Name into FirstName and LastName
            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                var parts = dto.Name.Trim().Split(' ', 2);
                user.FirstName = parts[0];
                user.LastName = parts.Length > 1 ? parts[1] : string.Empty;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully" });
        }

        public class ProfileUpdateDto
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }
    }
}