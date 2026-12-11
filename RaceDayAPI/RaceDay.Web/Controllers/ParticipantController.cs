using Microsoft.AspNetCore.Mvc;
using RaceDay.Web.Models;
using RaceDay.Web.Services;

namespace RaceDay.Web.Controllers
{
    public class ParticipantController : Controller
    {
        private readonly ApiClient _apiClient;

        public ParticipantController(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        //This is to browse the events with filtering options 
        public async Task<IActionResult> Browse(string searchString, string eventType)
        {
            var events = await _apiClient.GetAsync<List<EventModel>>("api/Events") ?? new List<EventModel>();

            if (!string.IsNullOrEmpty(searchString))
            {
                events = events.Where(e => e.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                                           e.Location.Contains(searchString, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(eventType))
            {
                events = events.Where(e => e.EventType.Equals(eventType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            ViewBag.SearchString = searchString;
            ViewBag.EventType = eventType;

            return View(events);
        }

        //This is to view the whole event's information and the available categories
        public async Task<IActionResult> Details(int id)
        {
            var eventItem = await _apiClient.GetAsync<EventModel>($"api/Events/{id}");
            if (eventItem == null) return NotFound();

            ViewBag.Categories = await _apiClient.GetAsync<List<CategoryViewModel>>($"api/Events/{id}/categories") ?? new List<CategoryViewModel>();

            return View(eventItem);
        }

        [HttpPost]
        public async Task<IActionResult> Enrol(int eventId, int categoryId)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new EnrolmentRequestModel
            {
                EventId = eventId,
                CategoryId = categoryId,
                ParticipantEmail = userEmail
            };

            var response = await _apiClient.PostAsync($"api/Events/{eventId}/enrol", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Successfully enrolled for the event!";
                return RedirectToAction(nameof(MyEnrolments));
            }

            //This captures the exact status code and error content for debugging
            var errorDetails = await response.Content.ReadAsStringAsync();
            TempData["ErrorMessage"] = $"Enrolment Failed [Status: {(int)response.StatusCode} {response.ReasonPhrase}] | Details: {errorDetails} | Sent CatId: {categoryId}";

            return RedirectToAction("Details", new { id = eventId });
        }

        [HttpGet]
        public async Task<IActionResult> MyEnrolments()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            var enrolments = await _apiClient.GetAsync<List<EnrolmentModel>>($"api/Participants/enrolments?email={userEmail}") ?? new List<EnrolmentModel>();

            return View("Enrolments", enrolments);
        }

        [HttpGet]
        public async Task<IActionResult> MyEnrollments()
        {
            return await MyEnrolments();
        }

        //This section is to see your own results page 
        public async Task<IActionResult> MyResults()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            var results = await _apiClient.GetAsync<List<ParticipantResultViewModel>>($"api/Participants/my-results?email={userEmail}")
                         ?? new List<ParticipantResultViewModel>();

            return View("Results", results);
        }

        //This section is to see your own profile page 
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            var profile = await _apiClient.GetAsync<ParticipantProfileViewModel>($"api/Participants/profile?email={userEmail}") ?? new ParticipantProfileViewModel();
            return View(profile);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(ParticipantProfileViewModel model)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            model.Email = userEmail;

            var updatePayload = new
            {
                Name = model.Name,
                Email = model.Email
            };

            var response = await _apiClient.PutAsync("api/Participants/profile", updatePayload);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction(nameof(Profile));
            }

            TempData["ErrorMessage"] = "Failed to update profile. Please try again.";
            return View(model);
        }
    }
}
    //Reference List:

    //Microsoft, (2026). Filtering, sorting, and paging in ASP.NET Core MVC. Microsoft Learn.
    //[Online].Available at: https://learn.microsoft.com/en-us/aspnet/core/data/ef-mvc/sort-filter-page [Accessed 30 October 2026]
