using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDayAPI.Data;
using RaceDayAPI.DTOs;
using RaceDayAPI.Models;
using System.Security.Claims;

namespace RaceDayAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly RaceDayDbContext _context;

        public EventsController(RaceDayDbContext context)
        {
            _context = context;
        }

        //GET: api/events

        //Both the roles can view the events
        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var eventsWithCounts = await _context.Events
                .Include(e => e.Categories)
                .Select(e => new {
                    EventId = e.EventID,
                    OrganiserID = e.OrganiserID,
                    Name = e.Name,
                    Description = e.Description,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    EventType = e.EventType,
                    Status = e.Status,
                    BannerImageUrl = e.BannerImageUrl,
                    Categories = e.Categories,
                    TotalEnrolments = _context.Registrations
                        .Count(r => e.Categories.Select(c => c.CategoryID).Contains(r.CategoryID))
                })
                .ToListAsync();

            return Ok(eventsWithCounts);
        }

        //GET: api/events/{id}

        //This fetches a single event by ID for editing
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var raceEvent = await _context.Events
                .Include(e => e.Categories)
                .Where(e => e.EventID == id)
                .Select(e => new {
                    EventId = e.EventID,
                    OrganiserID = e.OrganiserID,
                    Name = e.Name,
                    Description = e.Description,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    EventType = e.EventType,
                    Status = e.Status,
                    BannerImageUrl = e.BannerImageUrl,
                    Categories = e.Categories.Select(c => new {
                        CategoryId = c.CategoryID,
                        EventId = c.EventID,
                        Name = c.Name,
                        DistanceKm = c.DistanceKm,
                        Price = c.Price,
                        MaxParticipants = c.MaxParticipants
                    })
                })
                .FirstOrDefaultAsync();

            if (raceEvent == null) return NotFound();

            return Ok(raceEvent);
        }

        //POST: api/events

        //The organisers can create events
        [HttpPost]
        [Authorize(Roles = "Organiser")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateEvent([FromForm] EventDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int organiserId = int.Parse(userIdClaim!);

            string? bannerImageUrl = null;

            //This handles the optional image upload
            if (dto.BannerImage != null && dto.BannerImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.BannerImage.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.BannerImage.CopyToAsync(fileStream);
                }

                bannerImageUrl = "/images/" + uniqueFileName;
            }

            var raceEvent = new Event
            {
                OrganiserID = organiserId,
                Name = dto.Name,          
                Description = dto.Description,
                Location = dto.Location,
                EventDate = dto.EventDate,
                EventType = dto.EventType, 
                Status = dto.Status,
                BannerImageUrl = bannerImageUrl
            };

            _context.Events.Add(raceEvent);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Event created successfully.", eventId = raceEvent.EventID });
        }

        //PUT: api/events/{id}

        //The organisers can update events
        [HttpPut("{id}")]
        [Authorize(Roles = "Organiser")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateEvent(int id, [FromForm] EventDto dto)
        {
            var raceEvent = await _context.Events.FindAsync(id);
            if (raceEvent == null) return NotFound();

            string? bannerImageUrl = raceEvent.BannerImageUrl;

            //This handles optional new image upload during edit
            if (dto.BannerImage != null && dto.BannerImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + dto.BannerImage.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.BannerImage.CopyToAsync(fileStream);
                }

                bannerImageUrl = "/images/" + uniqueFileName;
            }

            raceEvent.Name = dto.Name;         
            raceEvent.Description = dto.Description;
            raceEvent.Location = dto.Location;
            raceEvent.EventDate = dto.EventDate;
            raceEvent.EventType = dto.EventType; 
            raceEvent.Status = dto.Status;
            raceEvent.BannerImageUrl = bannerImageUrl;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Event updated successfully." });
        }

        //DELETE: api/events/{id}

        //The organisers can delete events
        [HttpDelete("{id}")]
        [Authorize(Roles = "Organiser")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var raceEvent = await _context.Events.FindAsync(id);
            if (raceEvent == null)
            {
                return NotFound(new { message = "Event not found." });
            }

            //This is to get all category IDs for this event
            var categoryIds = await _context.Categories
                .Where(c => c.EventID == id)
                .Select(c => c.CategoryID)
                .ToListAsync();

            if (categoryIds.Any())
            {
                //This is to find and remove all registrations for these categories
                var registrations = await _context.Registrations
                    .Where(r => categoryIds.Contains(r.CategoryID))
                    .ToListAsync();

                var registrationIds = registrations.Select(r => r.RegistrationID).ToList();

                //This is to find and remove all results associated with those registrations
                var results = await _context.Results
                    .Where(res => registrationIds.Contains(res.RegistrationID))
                    .ToListAsync();

                if (results.Any())
                {
                    _context.Results.RemoveRange(results);
                }

                if (registrations.Any())
                {
                    _context.Registrations.RemoveRange(registrations);
                }

                //This is to remove all the categories for this event
                var categories = await _context.Categories
                    .Where(c => c.EventID == id)
                    .ToListAsync();

                _context.Categories.RemoveRange(categories);
            }

            //This is to remove the event itself
            _context.Events.Remove(raceEvent);

            //This is to commit the full cascade delete to the database
            await _context.SaveChangesAsync();

            return Ok(new { message = "Event deleted successfully." });
        }

        //POST: api/events/categories

        //The organisers can define the age or distance categories
        [HttpPost("categories")]
        [Authorize(Roles = "Organiser")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            var category = new Category
            {
                EventID = dto.EventID,
                Name = dto.Name,
                DistanceKm = dto.DistanceKm,
                Price = dto.Price,
                MaxParticipants = dto.MaxParticipants
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Category added successfully.", categoryId = category.CategoryID });
        }



        //GET: api/events/{id}/categories
        [HttpGet("{id}/categories")]
        public async Task<IActionResult> GetCategoriesForEvent(int id)
        {
            var categories = await _context.Categories
                .Where(c => c.EventID == id)
                .ToListAsync();
            return Ok(categories);
        }

        //GET: api/events/{id}/enrolments
        [HttpGet("{eventId}/enrolments")]
        public async Task<IActionResult> GetEnrolments(int eventId)
        {
            var enrolments = await _context.Registrations
                .Include(r => r.User)
                .Include(r => r.Category)
                    .ThenInclude(c => c.Event)
                .Where(r => r.Category != null && r.Category.EventID == eventId)
                .Select(r => new
                {
                    RegistrationId = r.RegistrationID,
                    ParticipantId = r.UserID,
                    EventId = r.Category.EventID,
                    EventName = r.Category.Event.Name ?? string.Empty,
                    EventDate = r.Category.Event.EventDate,
                    CategoryName = r.Category.Name ?? string.Empty,
                    ParticipantName = r.User != null ? (r.User.FirstName + " " + r.User.LastName).Trim() : "Participant",
                    Email = r.User != null ? r.User.Email : string.Empty,
                    Price = r.Category.Price,
                    Status = "Confirmed"
                })
                .ToListAsync();

            return Ok(enrolments);
        }

        //GET: api/events/{id}/results
        [HttpGet("{id}/results")]
        public async Task<IActionResult> GetEventResults(int id)
        {
            var categoryIds = await _context.Categories
                .Where(c => c.EventID == id)
                .Select(c => c.CategoryID)
                .ToListAsync();

            var registrationIds = await _context.Registrations
                .Where(r => categoryIds.Contains(r.CategoryID))
                .Select(r => r.RegistrationID)
                .ToListAsync();

            var results = await _context.Results
                .Where(r => registrationIds.Contains(r.RegistrationID))
                .ToListAsync();

            return Ok(results);
        }

        //POST: api/events/{id}/results
        [HttpPost("{eventId}/results")]
        public async Task<IActionResult> SaveResults(int eventId, [FromBody] List<ResultEntryDto> results)
        {
            foreach (var item in results)
            {
                if (!string.IsNullOrEmpty(item.FinishTime) && TimeSpan.TryParse(item.FinishTime, out var parsedTime))
                {
                    var resultEntity = new Result
                    {
                        RegistrationID = item.ParticipantId,
                        FinishTime = parsedTime,
                        OverallPosition = item.Position,
                        CategoryPosition = item.Position
                    };
                    _context.Results.Add(resultEntity);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Results saved successfully." });
        }

        [HttpPost("enter-race")]

        //The bouncer checks if the logged-in user is a Participant
        [Authorize(Roles = "Participant")]
        public IActionResult EnterRace()
        {
            return Ok(new { message = "You have successfully entered the race!" });
        }

        //DTO for handling participant enrolment requests
        public class EnrolmentRequestDto
        {
            public int EventId { get; set; }
            public int CategoryId { get; set; }
            public string ParticipantEmail { get; set; } = string.Empty;
        }

        //POST: api/events/{id}/enrol

        [HttpPost("{id}/enrol")]
        [Authorize(Roles = "Participant")]
        public async Task<IActionResult> EnrolInEvent(int id, [FromBody] EnrolmentRequestDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.ParticipantEmail);
            if (user == null) return BadRequest(new { message = "Participant user account not found." });

            //This checks if there any enrolled already in this category or event
            var existingRegistration = await _context.Registrations
     .FirstOrDefaultAsync(r => r.UserID == user.UserID && r.CategoryID == dto.CategoryId);

            if (existingRegistration != null)
            {
                return BadRequest(new { message = "You are already enrolled in this event." });
            }

            var registration = new Registration
            {
                CategoryID = dto.CategoryId,
                UserID = user.UserID,
                RegistrationDate = DateTime.UtcNow,
                
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Successfully enrolled for the event." });
        }
        public class ResultEntryDto
        {
            public int ParticipantId { get; set; }
            public string FinishTime { get; set; } = string.Empty;
            public int Position { get; set; }
        }
    }
}