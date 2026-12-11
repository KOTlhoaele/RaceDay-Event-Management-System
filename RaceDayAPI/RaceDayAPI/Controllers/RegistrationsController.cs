using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDayAPI.Data;
using RaceDayAPI.DTOs;
using RaceDayAPI.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RaceDayAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public RegistrationsController(RaceDayDbContext context)
        {
            _context = context;
        }

        //POST: api/registrations/enter

        //The participants enter an event by selecting a category
        [HttpPost("enter")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> EnterEvent([FromBody] EnrolmentDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int participantId = int.Parse(userIdClaim!);

            //This is to generate a simple race number
            int raceNumber = Random.Shared.Next(100, 999);

            var registration = new Registration
            {
                UserID = participantId,
                CategoryID = dto.CategoryID,
                RegistrationDate = DateTime.Now,
                PaymentStatus = "Completed",
                RaceNumber = raceNumber
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Enrolled successfully!", raceNumber = raceNumber });
        }

        // GET: api/registrations/organiser-view

        // Organisers can view all enrolments for their events
        [HttpGet("organiser-view")]
        [Authorize(Roles = "Organiser")]
        public async Task<IActionResult> GetOrganiserEnrolments()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int organiserId = int.Parse(userIdClaim!);

            var enrolments = await _context.Registrations
                .Include(r => r.User)
                .Include(r => r.Category)
                .ThenInclude(c => c.Event)
                .Where(r => r.Category.Event.OrganiserID == organiserId)
                .Select(r => new
                {
                    r.RegistrationID,
                    ParticipantName = $"{r.User.FirstName} {r.User.LastName}",
                    r.User.Email,
                    EventTitle = r.Category.Event.Name,
                    CategoryName = r.Category.Name,
                    r.RaceNumber,
                    r.PaymentStatus
                })
                .ToListAsync();

            return Ok(enrolments);
        }

        // POST: api/registrations/results

        //Organisers can capture finish times and positions
        [HttpPost("results")]
        [Authorize(Roles = "Organiser")]
        public async Task<IActionResult> CaptureResult([FromBody] ResultDto dto)
        {
            var result = new Result
            {
                RegistrationID = dto.RegistrationID,
                FinishTime = dto.FinishTime,
                OverallPosition = dto.OverallPosition,
                CategoryPosition = dto.CategoryPosition
            };

            _context.Results.Add(result);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Result captured successfully." });
        }

        // GET: api/registrations/my-results

        // Participants can view their own results
        [HttpGet("my-results")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> GetMyResults()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int participantId = int.Parse(userIdClaim!);

            var results = await _context.Results
                .Include(r => r.Registration)
                .ThenInclude(reg => reg.Category)
                .ThenInclude(cat => cat.Event)
                .Where(r => r.Registration.UserID == participantId)
                .Select(r => new
                {
                    EventTitle = r.Registration.Category.Event.Name,
                    CategoryName = r.Registration.Category.Name,
                    r.FinishTime,
                    r.OverallPosition,
                    r.CategoryPosition
                })
                .ToListAsync();

            return Ok(results);
        }
    }
}