using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;
using MovementUnlimited_Remake.ViewModels;
using System.Globalization;

namespace MovementUnlimited_Remake.Controllers
{

    public class ReportController : ElephantController
    {

        private readonly MovementUnlimitedContext _context;

        public ReportController(MovementUnlimitedContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(int? page, int? pageSizeID, int? StaffID, DateTime? startDate,
                DateTime? endDate, string? sessionType, string? searchClient, string sortDirection = "desc", string sortField = "SessionDate")
        {
            var sessions = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .AsNoTracking();


            if (StaffID.HasValue)
                sessions = sessions.Where(s => s.StaffID == StaffID);

            if (startDate.HasValue)
                sessions = sessions.Where(s => s.SessionDate >= startDate.Value);

            if (endDate.HasValue)
            {
                var endOfDay = endDate.Value.Date.AddDays(1);
                sessions = sessions.Where(s => s.SessionDate < endOfDay);
            }

            if (!string.IsNullOrEmpty(searchClient))
            {
                string term = searchClient.ToLower();
                sessions = sessions.Where(s =>
                    s.Client.FirstName.ToLower().Contains(term) ||
                    s.Client.LastName.ToLower().Contains(term));
            }

            if (!string.IsNullOrEmpty(sessionType) && sessionType != "All")
                sessions = sessions.Where(s => s.SessionType.Name == sessionType);

            int totalSessions = await sessions.CountAsync();

            //the percentages for session types
            var typeCounts = await sessions
                .GroupBy(s => s.SessionType.Name)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();

            var typePercentages = typeCounts.ToDictionary(
                x => x.Type,
                x => totalSessions == 0 ? 0 : (double)x.Count / totalSessions * 100
            );


            var allDaysOfWeek = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>();

            var topDays = await sessions
                .GroupBy(s => s.SessionDate.DayOfWeek)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToListAsync();

            // Ensure all days are represented for "Show All"
            var allTopDays = allDaysOfWeek
                .Select(d => new
                {
                    Day = d.ToString(), 
                    Count = topDays.FirstOrDefault(td => td.Day == d)?.Count ?? 0
                })
                .ToList();

            var allMonths = Enumerable.Range(1, 12);

            var topMonths = await sessions
                .GroupBy(s => s.SessionDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            // Ensure all months are represented for "Show All"
            var allTopMonths = allMonths
                .Select(m => new
                {
                    Month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m), // Convert number to month name
                    Count = topMonths.FirstOrDefault(tm => tm.Month == m)?.Count ?? 0
                })
                .ToList();

            // get all session exercises for the filtered sessions
            var sessionExercises = await _context.SessionExercises
                .Where(se => sessions.Select(s => s.ID).Contains(se.SessionID))
                .Include(se => se.Apparatus)
                .Include(se => se.Prop)
                .ToListAsync();

            // combine apparatus and props usage into one list
            var equipmentUsage = sessionExercises
                .Select(se => se.Apparatus != null ? se.Apparatus.Name : null)
                .Concat(sessionExercises.Select(se => se.Prop != null ? se.Prop.Name : null))
                .Where(name => !string.IsNullOrEmpty(name))
                .GroupBy(name => name)
                .Select(g => new { Equipment = g.Key!, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();

            // get top 3 for quick view
            var topEquipment = equipmentUsage.Take(3).ToList();



            // currently this doesnt matter since all date time are 000:00:00 but if we ever add time to the session date this will be ready to go
            var peakHour = await sessions
                .GroupBy(s => s.SessionDate.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .FirstOrDefaultAsync();


            var allSessionTypes = await _context.SessionTypes
                .Select(st => st.Name)
                .ToListAsync();

            string peakHourRange = peakHour != null
                ? $"{peakHour.Hour}:00 - {peakHour.Hour + 1}:00"
                : "N/A";

            sessions = sortDirection == "asc"
                ? sessions.OrderBy(s => s.SessionDate)
                : sessions.OrderByDescending(s => s.SessionDate);

            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, "SessionReport");
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);

            var pagedData = await PaginatedList<Session>.CreateAsync(
                sessions, page ?? 1, pageSize);

            //building the vm
            var vm = new SessionReportVM
            {
                Sessions = pagedData,
                StaffID = StaffID,
                StartDate = startDate,
                EndDate = endDate,
                SessionType = sessionType,
                SearchClient = searchClient,
                AllSessionTypes = allSessionTypes,
                TotalSessions = totalSessions,

                SessionTypeCounts = typeCounts.ToDictionary(x => x.Type, x => x.Count),
                SessionTypePercentages = typePercentages,
                TopEquipment = topEquipment.Select(e => (e.Equipment, e.Count)).ToList(),
                AllEquipment = equipmentUsage.Select(e => (e.Equipment, e.Count)).ToList(),

                TopDays = allTopDays.OrderByDescending(d => d.Count).Take(3)
                        .Select(d => (d.Day, d.Count)).ToList(),
                AllTopDays = allTopDays.Select(d => (d.Day, d.Count)).ToList(),

                TopMonths = allTopMonths.OrderByDescending(m => m.Count).Take(3)
                            .Select(m => (m.Month, m.Count)).ToList(),
                AllTopMonths = allTopMonths.Select(m => (m.Month, m.Count)).ToList(),

                PeakHourRange = peakHourRange
            };

            ViewData["StaffID"] = StaffID;
            ViewData["startDate"] = startDate;
            ViewData["endDate"] = endDate;
            ViewData["CurrentSessionType"] = sessionType;
            ViewData["searchClient"] = searchClient;
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            PopulateDropDownLists(StaffID);


            return View(vm);
        }


        private SelectList ClientSelectList(int? id)
        {
            var dQuery = from d in _context.Clients
                         orderby d.LastName, d.FirstName
                         select d;
            return new SelectList(dQuery, "ID", "SummaryName", id);
        }
        private SelectList StaffSelectList(int? id)
        {
            var dQuery = from d in _context.Staffs
                         orderby d.LastName, d.FirstName
                         select d;
            return new SelectList(dQuery, "ID", "FormalName", id);
        }
        private void PopulateDropDownLists(int? staffID = null, int? clientID = null)
        {
            ViewData["StaffID"] = StaffSelectList(staffID);
            ViewData["ClientID"] = ClientSelectList(clientID);
        }
    }
}


