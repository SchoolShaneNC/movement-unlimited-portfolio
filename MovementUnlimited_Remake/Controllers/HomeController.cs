using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.ViewModels;

namespace MovementUnlimited_Remake.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovementUnlimitedContext _context;

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, MovementUnlimitedContext context)
        {
            _logger = logger;
            _context = context;

        }

        public IActionResult Index()
        {
            var model = new RecentSessionVM
            {
                RecentSessions = _context.Sessions
                 .Include(s => s.Client)
                 .Include(s => s.SessionType)
                 .Include(s => s.Staff)
                 .OrderByDescending(s => s.SessionDate)
                 .Take(5)
                 .ToList()
            };

            return View(model);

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

        public IActionResult Help()
        {
            return View();
        }

    }
}