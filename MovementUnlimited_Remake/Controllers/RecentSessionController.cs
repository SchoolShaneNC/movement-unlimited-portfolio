using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.ViewModels;

namespace MovementUnlimited_Remake.Controllers
{
    public class RecentSessionController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;
        public RecentSessionController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new RecentSessionVM
            {
                RecentSessions = _context.Sessions
                    .OrderByDescending(s => s.SessionDate)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }
    }
}
