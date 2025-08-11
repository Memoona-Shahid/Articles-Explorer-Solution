using ArticlesExplorer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using WebApi1.Model;

namespace ArticlesExplorer.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _factory;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory factory)
        {
            _logger = logger;
            _factory = factory;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Articles(string search = "", int page = 1, int pageSize = 12)
        {
            HttpClient client = _factory.CreateClient("WebApi1");

            try
            {
                var response = await client.GetAsync("GETALLARTICLE");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"API call failed";
                    return View(new List<ArticlesView>());
                }

                var stream = await response.Content.ReadAsStreamAsync();
                var allArticles = await JsonSerializer.DeserializeAsync<List<ArticlesView>>(stream,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (allArticles == null)
                {
                    ViewBag.Error = "No data received";
                    return View(new List<ArticlesView>());
                }

              
                if (!string.IsNullOrWhiteSpace(search))
                {
                    allArticles = allArticles
                        .Where(a => a.Title != null && a.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                
                int totalItems = allArticles.Count;
                var pagedArticles = allArticles
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
                ViewBag.Search = search;

                return View(pagedArticles);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Exception occurred: {ex.Message}";
                return View(new List<ArticlesView>());
            }
        }

        [HttpGet]
        public IActionResult Details(string title, string description, string imageUrl, string sourceIcon, string sourceName, string sourceUrl)
        {
            var article = new ArticlesView
            {

                Title = title,
                Description = description,
                Image_Url = imageUrl,
                Source_Icon = sourceIcon,
                Source_Name = sourceName,
                Source_Url = sourceUrl
            };

            return View(article);
        }
        [HttpGet]
        public IActionResult ChangeView()
        {
            return RedirectToAction("AddArticle");
        }

        
        public IActionResult AddArticle()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> AddArticle(ArticlesView article)
        {
            if (!ModelState.IsValid)
            {
                return View(article);
            }
            HttpClient client = _factory.CreateClient("WebApi1");
            var response = await client.PostAsJsonAsync("ADDNEWARTICLE", article);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to add article";
                return View(article);
            }
            return RedirectToAction("Articles");
        }
        
    }
}