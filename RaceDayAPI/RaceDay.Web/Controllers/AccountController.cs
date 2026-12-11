using Microsoft.AspNetCore.Mvc;
using RaceDay.Web.Models;
using RaceDay.Web.Services;

namespace RaceDay.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiClient _apiClient;

        public AccountController(ApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //This is to send the login details to the API
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = await _apiClient.PostAsync("api/Auth/login", model);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponseModel>();

                if (response.Headers.TryGetValues("Set-Cookie", out var cookieValues))
                {
                    foreach (var cookie in cookieValues)
                    {
                        Response.Headers.Append("Set-Cookie", cookie);
                    }
                }

                HttpContext.Session.SetString("UserEmail", model.Email);
                HttpContext.Session.SetString("UserRole", result?.Role ?? "Participant");

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid credentials.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = await _apiClient.PostAsync("api/Auth/register", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registration successful! You can now log in.";
                return RedirectToAction("Login");
            }

            var errorContent = await response.Content.ReadAsStringAsync();

            //This is a fallback in case the response is empty
            var displayMessage = string.IsNullOrWhiteSpace(errorContent)
                ? "Registration failed. Please check your details."
                : errorContent;

            ModelState.AddModelError("", displayMessage);
            return View(model);
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            //This redirects straight to the ResetPassword view
            return RedirectToAction("ResetPassword", new { email = model.Email });
        }

        [HttpGet]
        public IActionResult ResetPassword(string email)
        {
            var model = new ResetPasswordModel { Email = email };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _apiClient.PostAsync("api/auth/reset-password", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Password updated successfully! You can now log in.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError(string.Empty, "Failed to reset password. Please try again.");
            return View(model);
        }

        public IActionResult Logout()
        {
            //This is to clear all the session data
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}