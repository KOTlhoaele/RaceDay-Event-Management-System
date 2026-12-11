using Microsoft.AspNetCore.Mvc;
using RaceDay.Web.Models;
using RaceDay.Web.Services;
using System.Diagnostics;

namespace RaceDay.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiClient _apiClient;

        //This inserts the ApiClient class so that the home page can fetch all events
        public HomeController(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IActionResult> Index(string searchString, string eventType)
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
            ViewBag.TotalEvents = events.Count;
            ViewBag.TotalEnrolments = events.Sum(e => e.TotalEnrolments);

            return View(events);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

//Reference List:

//Walther, S. (2026) ASP.NET MVC Controller Overview (C#). Microsoft Learn.
//[Online]. Available at: https://learn.microsoft.com/en-us/aspnet/mvc/overview/older-versions-1/controllers-and-routing/aspnet-mvc-controllers-overview-cs 
//[Accessed: 30 October 2026]
