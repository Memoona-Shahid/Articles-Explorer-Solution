using ArticlesExplorer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ArticlesExplorer.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _factory;

        public AccountController(IHttpClientFactory factory) => _factory = factory;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            HttpClient client = _factory.CreateClient("WebApi1");

            var response = await client.PostAsJsonAsync("http://localhost:5043/auth/login", model);

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Raw Response: " + json);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View();
            }

            var result = JsonSerializer.Deserialize<LoginResponse>(json);

            if (string.IsNullOrEmpty(result?.Token) || string.IsNullOrEmpty(result?.RefreshToken))
            {
                ModelState.AddModelError("", "Login failed. Invalid token response.");
                return View();
            }

            HttpContext.Session.SetString("Token", result.Token);
            HttpContext.Session.SetString("RefreshToken", result.RefreshToken);

            return RedirectToAction("Articles", "Home");
        }

        [HttpGet]
        public IActionResult Signup() => View();

        [HttpPost]
        public async Task<IActionResult> Signup(SignUp model)
        {
            HttpClient client = _factory.CreateClient("WebApi1");
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var response = await client.PostAsJsonAsync("http://localhost:5043/auth/register", model);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Registration failed");
                return View();
            }


            return RedirectToAction("Login");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Token");
            return RedirectToAction("Login");
        }


    }

}
