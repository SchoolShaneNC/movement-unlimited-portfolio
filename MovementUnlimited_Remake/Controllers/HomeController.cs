using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.ViewModels;
using System.Diagnostics;

namespace MovementUnlimited_Remake.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovementUnlimitedContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<IdentityUser> _userManager;

        public HomeController(
            ILogger<HomeController> logger,
            MovementUnlimitedContext context,
            UserManager<IdentityUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Index()
        {
            // Base query
            var sessionsQuery = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .AsQueryable();

            // Apply role filter for non-admin users
            if (!User.IsInRole("Admin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser != null)
                {
                    var staff = await _context.Staffs
                        .FirstOrDefaultAsync(s => s.ID.ToString() == currentUser.UserName);

                    if (staff != null)
                    {
                        sessionsQuery = sessionsQuery.Where(s => s.StaffID == staff.ID);
                    }
                    else
                    {
                        sessionsQuery = sessionsQuery.Where(s => false);
                    }
                }
                else
                {
                    sessionsQuery = sessionsQuery.Where(s => false);
                }
            }

            // Compute TotalClients FIRST
            int totalClients;

            if (!User.IsInRole("Admin"))
            {
                totalClients = await sessionsQuery
                    .Select(s => s.ClientID)
                    .Distinct()
                    .CountAsync();
            }
            else
            {
                totalClients = await _context.Clients.CountAsync();
            }

            var model = new RecentSessionVM
            {
                RecentSessions = await sessionsQuery
                    .OrderByDescending(s => s.SessionDate)
                    .Take(15)
                    .ToListAsync(),

                TotalClients = totalClients,

                TotalSessions = await sessionsQuery.CountAsync(),

                CompletedSessions = await sessionsQuery
                    .CountAsync(s => s.SessionStatus == SessionStatus.Completed),

                IncompleteSessions = await sessionsQuery
                    .CountAsync(s => s.SessionStatus == SessionStatus.Incomplete),

                ArchivedSessions = await sessionsQuery
                    .CountAsync(s => s.SessionStatus == SessionStatus.Archived)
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
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        public IActionResult Help()
        {
            return View();
        }
    }
}