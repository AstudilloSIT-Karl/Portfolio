
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Portfolio.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string username,
            string password)
        {
            var editorUsername =
                _configuration["Editor:Username"];

            var editorPassword =
                _configuration["Editor:Password"];

            if (string.IsNullOrWhiteSpace(editorUsername) ||
                string.IsNullOrWhiteSpace(editorPassword))
            {
                ModelState.AddModelError(
                    "",
                    "Editor login is not configured."
                );

                return View();
            }

            if (username != editorUsername ||
                password != editorPassword)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid username or password."
                );

                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, editorUsername),
                new Claim(ClaimTypes.Role, "Editor")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index", "Home");
        }

        // POST: Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Home");
        }
    }
}
