using Microsoft.AspNetCore.Mvc;
using RaceDay.Web.Models;
using RaceDay.Web.Services;

namespace RaceDay.Web.Controllers
{
    public class EventController : Controller
    {
        private readonly ApiClient _apiClient;

        public EventController(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        //This is the organiser dashboard and event management
        public async Task<IActionResult> ManageEvents()
        {
            var events = await _apiClient.GetAsync<List<EventModel>>("api/Events") ?? new List<EventModel>();
            return View(events);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(EventModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = await _apiClient.PostMultipartAsync("api/Events", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction(nameof(ManageEvents));
            }

            var errorContent = await response.Content.ReadAsStringAsync();

            
            ModelState.AddModelError("", $"API Error ({response.StatusCode}): {errorContent}");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var eventItem = await _apiClient.GetAsync<EventModel>($"api/Events/{id}");
            if (eventItem == null) return NotFound();

            return View(eventItem);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Edit(int id, EventModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = await _apiClient.PutMultipartAsync($"api/Events/{id}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Event updated successfully!";
                return RedirectToAction(nameof(ManageEvents));
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {errorContent}");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _apiClient.DeleteAsync($"api/Events/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Event deleted successfully!";
            }
            return RedirectToAction(nameof(ManageEvents));
        }


        // This is the category management page
        public async Task<IActionResult> Categories(int eventId)
        {
            ViewBag.EventId = eventId;
            var categories = await _apiClient.GetAsync<List<CategoryViewModel>>($"api/Events/{eventId}/categories") ?? new List<CategoryViewModel>();
            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(int eventId, CategoryViewModel model)
        {
            model.EventId = eventId;

            var response = await _apiClient.PostAsync("api/Events/categories", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Category added successfully!";
                return RedirectToAction(nameof(Categories), new { eventId = eventId });
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            TempData["ErrorMessage"] = $"Failed to add category: {errorContent}";
            return RedirectToAction(nameof(Categories), new { eventId = eventId });
        }

        // This is for the enrolment page which views participants enrolled for a specific event
        [HttpGet]
        public async Task<IActionResult> Enrolments(int eventId)
        {
            var apiEnrolments = await _apiClient.GetAsync<List<EnrolmentModel>>($"api/Events/{eventId}/enrolments")
                                 ?? new List<EnrolmentModel>();

            return View(apiEnrolments);
        }

        [HttpGet]
        public async Task<IActionResult> Results(int eventId)
        {
            var apiEnrolments = await _apiClient.GetAsync<List<EnrolmentModel>>($"api/Events/{eventId}/enrolments")
                                 ?? new List<EnrolmentModel>();

            var resultList = apiEnrolments.Select(e => new ResultEntryModel
            {
                ParticipantId = e.RegistrationId,
                ParticipantName = e.ParticipantName ?? e.Email,
                CategoryName = e.CategoryName,
                FinishTime = null,
                Position = 0
            }).ToList();

            ViewBag.EventId = eventId;
            return View(resultList);
        }

        [HttpPost]
        public async Task<IActionResult> SaveResults(int eventId, List<ResultEntryModel> results)
        {
            await _apiClient.PostAsync($"api/Events/{eventId}/results", results);
            TempData["SuccessMessage"] = "Race results published successfully!";
            return RedirectToAction(nameof(ManageEvents));
        }
    }
}
//Reference List:
//YouTube (Feb 19, 2024), 23. Creating a New Controller and a View in ASP.NET MVC.
//[Online]. Available at: https://www.youtube.com/watch?v=uaHwOu5pQgA [Accessed: 30 October 2026]