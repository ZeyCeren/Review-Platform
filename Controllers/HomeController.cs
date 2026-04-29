using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ReviewPlatform1.Models;

namespace ReviewPlatform1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var dummyGames = new List<Game>
            {
                new Game { Id = 1, Title = "The Witcher 3: Wild Hunt", ReleaseDate = "2015-05-18", Rating = 4.9, ImageUrl = "https://cdn.akamai.steamstatic.com/steam/apps/292030/header.jpg" },
                new Game { Id = 2, Title = "Red Dead Redemption 2", ReleaseDate = "2018-10-26", Rating = 4.8, ImageUrl = "https://cdn.akamai.steamstatic.com/steam/apps/1174180/header.jpg" },
                new Game { Id = 3, Title = "Cyberpunk 2077", ReleaseDate = "2020-12-10", Rating = 4.3, ImageUrl = "https://cdn.akamai.steamstatic.com/steam/apps/1091500/header.jpg" }
            };
            return View(dummyGames);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
