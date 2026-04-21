using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;
using MovementUnlimited_Remake.ViewModels;
using QuestPDF.Fluent;
using System.Globalization;

namespace MovementUnlimited_Remake.Controllers
{
    [Authorize]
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
            var sessions = GetFilteredSessions(StaffID, startDate, endDate, sessionType, searchClient);

            var allSessionTypes = await _context.SessionTypes
                .Select(st => st.Name)
                .ToListAsync();

            var analytics = await GetAnalytics(sessions);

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

                TotalSessions = analytics.totalSessions,
                SessionTypeCounts = analytics.typeCounts,
                SessionTypePercentages = analytics.typePercentages,

                TopDays = analytics.topDays,
                AllTopDays = analytics.allDays,

                TopMonths = analytics.topMonths,
                AllTopMonths = analytics.allMonths,

                TopEquipment = analytics.topEquipment,
                AllEquipment = analytics.allEquipment,

                PeakHourRange = analytics.peakHourRange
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
        public async Task<IActionResult> ExportReportPDF(int? StaffID, DateTime? startDate, DateTime? endDate,
             string? sessionType, string? searchClient, string sortDirection = "desc")
        {
            // Get filtered sessions
            var sessions = GetFilteredSessions(StaffID, startDate, endDate, sessionType, searchClient)
                .Include(s => s.Client)
                .Include(s => s.Staff)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionExercises)
                    .ThenInclude(se => se.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(se => se.Prop)
                .AsNoTracking();

            // Sort sessions
            sessions = sortDirection == "asc"
                ? sessions.OrderBy(s => s.SessionDate)
                : sessions.OrderByDescending(s => s.SessionDate);

            var sessionList = await sessions.ToListAsync();

            // Get full analytics
            var analytics = await GetAnalytics(sessions);

            //Generate PDF
            byte[] pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    // Header
                    page.Header().Row(row =>
                    {
                        row.ConstantItem(80).Height(40).Image("wwwroot/images/MU-logo.png");
                        row.RelativeItem().AlignCenter().AlignMiddle()
                           .Text("Session Report").FontSize(18).Bold().FontColor("#624b78");
                        row.ConstantItem(80);
                    });


                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        //first page 

                        column.Item().Text("Report Summary").FontSize(18).Bold().FontColor("#624b78");
                        column.Item().PaddingVertical(10);

                        // Filters Box
                        column.Item().Border(2).BorderColor("#624b78").Padding(10).Column(f =>
                        {
                            f.Item().Text("Filters").Bold().FontColor("#624b78");
                            f.Item().Text($"Instructor: {(StaffID.HasValue ? sessionList.FirstOrDefault()?.Staff?.FormalName ?? "All" : "All")}");
                            f.Item().Text($"Date: {startDate?.ToString("MMM dd, yyyy") ?? "All"} - {endDate?.ToString("MMM dd, yyyy") ?? "All"}");
                            f.Item().Text($"Type: {sessionType ?? "All"}");
                            f.Item().Text($"Client: {searchClient ?? "All"}");
                        });

                        column.Item().PaddingVertical(10);


                        column.Item().Row(row =>
                        {
                            // Session Types
                            row.RelativeItem().Border(2).BorderColor("#624b78").Padding(10).Column(c =>
                            {
                                c.Item().Text("Session Types").Bold().FontColor("#624b78");
                                foreach (var kvp in analytics.typeCounts)
                                {
                                    c.Item().Text($"{kvp.Key}: {kvp.Value}");
                                }
                            });

                            // Days
                            row.RelativeItem().Border(2).BorderColor("#624b78").Padding(10).Column(c =>
                            {
                                c.Item().Text("Days").Bold().FontColor("#624b78");
                                foreach (var d in analytics.allDays)
                                {
                                    c.Item().Text($"{d.Day.Substring(0, 3)}: {d.Count}");
                                }
                            });
                        });

                        column.Item().PaddingVertical(10);

                        column.Item().Row(row =>
                        {
                            // Months
                            row.RelativeItem().Border(2).BorderColor("#624b78").Padding(10).Column(c =>
                            {
                                c.Item().Text("Months").Bold().FontColor("#624b78");

                                c.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    var months = analytics.allMonths.ToList();
                                    int half = (int)Math.Ceiling(months.Count / 2.0);

                                    for (int i = 0; i < half; i++)
                                    {
                                        table.Cell().Padding(2).Text($"{months[i].Month.Substring(0, 3)}: {months[i].Count}");

                                        if (i + half < months.Count)
                                        {
                                            table.Cell().Padding(2).Text($"{months[i + half].Month.Substring(0, 3)}: {months[i + half].Count}");
                                        }
                                        else
                                        {
                                            table.Cell().Text("");
                                        }
                                    }
                                });
                            });

                            // Equipment
                            row.RelativeItem().Border(2).BorderColor("#624b78").Padding(10).Column(c =>
                            {
                                c.Item().Text("Equipment").Bold().FontColor("#624b78");
                                foreach (var e in analytics.allEquipment.Take(10))
                                {
                                    c.Item().Text($"{e.Equipment}: {e.Count}");
                                }
                            });
                        });

                        column.Item().PaddingVertical(10);

                        column.Item().Background("#a2d45e").Padding(10)
                            .Text($"Total Sessions: {analytics.totalSessions}")
                            .Bold();

                        // session information pages
                        foreach (var session in sessionList)
                        {
                            column.Item().PageBreak();

                            column.Item().Border(1).BorderColor("#CCC").Padding(10).Column(c =>
                            {
                                // Header
                                c.Item().Background("#624b78").Padding(6)
                                    .Text($"{session.SessionDate:MMMM dd, yyyy} | {session.Client.SummaryName}")
                                    .FontColor("#FFFFFF").Bold();

                                c.Item().PaddingTop(5)
                                    .Text($"Instructor: {session.Staff?.FormalName ?? "N/A"}");

                                if (session.SessionSOAP != null)
                                {
                                    c.Item().PaddingTop(8).Text("SOAP Notes").Bold().FontColor("#624b78");

                                    void AddSoapBlock(string label, string? value)
                                    {
                                        if (!string.IsNullOrWhiteSpace(value))
                                        {
                                            c.Item().PaddingTop(5).Column(block =>
                                            {
                                                block.Item().Text(label).Bold().FontColor("#624b78");
                                                block.Item().LineHorizontal(1).LineColor("#a2d45e");
                                                block.Item().PaddingTop(2).Text(value).FontSize(10);
                                            });
                                        }
                                    }

                                    AddSoapBlock("Goals", session.SessionSOAP.Goals);
                                    AddSoapBlock("Health History", session.SessionSOAP.HealthHistory);
                                    AddSoapBlock("Subjective", session.SessionSOAP.SubjectiveReports);
                                    AddSoapBlock("Objective", session.SessionSOAP.ObjectiveFindings);
                                    AddSoapBlock("Plan", session.SessionSOAP.Plan);
                                    AddSoapBlock("Comments", session.SessionSOAP.GeneralComments);
                                }

                                // Exercises
                                c.Item().PaddingTop(8).Text("Exercises").Bold().FontColor("#624b78");

                                c.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(3);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Background("#624b78").Padding(4).Text("Exercise").FontColor("#FFF").Bold();
                                        header.Cell().Background("#624b78").Padding(4).Text("Apparatus").FontColor("#FFF").Bold();
                                        header.Cell().Background("#624b78").Padding(4).Text("Prop").FontColor("#FFF").Bold();
                                        header.Cell().Background("#624b78").Padding(4).Text("Spring").FontColor("#FFF").Bold();
                                        header.Cell().Background("#624b78").Padding(4).Text("Comments").FontColor("#FFF").Bold();
                                    });

                                    if (session.SessionExercises != null && session.SessionExercises.Any())
                                    {
                                        for (int i = 0; i < session.SessionExercises.Count; i++)
                                        {
                                            var ex = session.SessionExercises[i];

                                            table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Exercise));
                                            table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Apparatus?.Name ?? ""));
                                            table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Prop?.Name ?? ""));
                                            table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Spring ?? ""));
                                            table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Comments ?? ""));

                                            //Green line between exercises, but not after the last one
                                            if (i < session.SessionExercises.Count - 1)
                                            {
                                                table.Cell().ColumnSpan(5)
                                                    .PaddingVertical(2)
                                                    .LineHorizontal(1)
                                                    .LineColor("#a2d45e");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        table.Cell().ColumnSpan(5)
                                            .Padding(10)
                                            .AlignCenter()
                                            .Text("No entered exercise data")
                                            .Italic()
                                            .FontColor("#808080");
                                    }
                                });

                            });
                        }
                    });

                    // Footer
                    page.Footer().Row(row =>
                    {
                        row.RelativeItem().Text($"Created: {DateTime.Now:yyyy-MM-dd HH:mm}").FontSize(10).FontColor("#808080");
                        row.RelativeItem().AlignRight().Text(text =>
                        {
                            text.Span("Page ").FontSize(10).FontColor("#808080");
                            text.CurrentPageNumber().FontSize(10).FontColor("#808080");
                            text.Span(" of ").FontSize(10).FontColor("#808080");
                            text.TotalPages().FontSize(10).FontColor("#808080");
                        });
                    });
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", $"SessionReport_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }


        public IActionResult ExportSessionPDF(int sessionId)
        {
            var session = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Prop)
                .FirstOrDefault(s => s.ID == sessionId);


            if (session == null) return NotFound("Session not found.");

            byte[] pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);

                    page.Header().Row(row =>
                    {
                        row.ConstantItem(80).Height(40).Image("wwwroot/images/MU-logo.png");
                        row.RelativeItem().AlignCenter().AlignMiddle()
                            .Text("Session Report").FontSize(18).Bold().FontColor("#624b78");
                        row.ConstantItem(80);
                    });
                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Item().Border(1).BorderColor("#CCC").Padding(10).Column(c =>
                        {
                            //Header
                            c.Item().Background("#624b78").Padding(6)
                                .Text($"{session.SessionDate:MMMM dd, yyyy} | {session.Client.SummaryName}")
                                .FontColor("#FFFFFF").Bold();

                            c.Item().PaddingTop(5)
                                .Text($"Instructor: {session.Staff?.FormalName ?? "N/A"}");

                            c.Item().Text($"Type: {session.SessionType?.Name ?? "N/A"}");
                            c.Item().Text($"Status: {session.SessionStatus}");

                            c.Item().PaddingTop(10);

                            c.Item().Row(row =>
                            {
                                //Admin
                                row.RelativeItem().Border(2).BorderColor("#624b78").Padding(10).Column(col =>
                                {
                                    col.Item().Text("Admin").Bold().FontColor("#624b78");
                                    col.Item().Text($"Paid: {(session.IsPaid ? "Yes" : "No")}");
                                    col.Item().Text($"Cancelled: {(session.IsCancelled ? "Yes" : "No")}");
                                    col.Item().Text($"Ready: {(session.IsReadyToProgress ? "Yes" : "No")}");
                                    col.Item().Text($"Course Correction: {(session.IsCourseCorrectionNeed ? "Yes" : "No")}");

                                    if (!string.IsNullOrWhiteSpace(session.AdminNote))
                                        col.Item().Text($"Note: {session.AdminNote}");
                                });

                                //Insurance
                                row.RelativeItem().Border(2).BorderColor("#624b78").Padding(10).Column(col =>
                                {
                                    col.Item().Text("Insurance").Bold().FontColor("#624b78");

                                    if (!string.IsNullOrWhiteSpace(session.InsuranceCompany))
                                        col.Item().Text($"Company: {session.InsuranceCompany}");

                                    col.Item().Text($"Coverage: ${session.CoverageAmountPerYear}");
                                    col.Item().Text($"Used: ${session.OngoingAmountUsed}");
                                    col.Item().Text($"Physio: {session.PhysioTherapist}");
                                });
                            });

                            //SOAP Notes section

                            if (session.SessionSOAP != null)
                            {
                                c.Item().PaddingTop(8).Text("SOAP Notes").Bold().FontColor("#624b78");

                                void AddSoap(string label, string? value)
                                {
                                    if (!string.IsNullOrWhiteSpace(value))
                                    {
                                        c.Item().PaddingTop(5).Column(block =>
                                        {
                                            block.Item().Text(label).Bold().FontColor("#624b78");
                                            block.Item().LineHorizontal(1).LineColor("#a2d45e");
                                            block.Item().Text(value).FontSize(10);
                                        });
                                    }
                                }

                                AddSoap("Goals", session.SessionSOAP.Goals);
                                AddSoap("Health History", session.SessionSOAP.HealthHistory);
                                AddSoap("Subjective", session.SessionSOAP.SubjectiveReports);
                                AddSoap("Objective", session.SessionSOAP.ObjectiveFindings);
                                AddSoap("Plan", session.SessionSOAP.Plan);
                            }

                            //exercise table

                            c.Item().PaddingTop(8).Text("Exercises").Bold().FontColor("#624b78");

                            c.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(3);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background("#624b78").Padding(4).Text("Exercise").FontColor("#FFF").Bold();
                                    header.Cell().Background("#624b78").Padding(4).Text("Apparatus").FontColor("#FFF").Bold();
                                    header.Cell().Background("#624b78").Padding(4).Text("Prop").FontColor("#FFF").Bold();
                                    header.Cell().Background("#624b78").Padding(4).Text("Spring").FontColor("#FFF").Bold();
                                    header.Cell().Background("#624b78").Padding(4).Text("Comments").FontColor("#FFF").Bold();
                                });

                                if (session.SessionExercises != null && session.SessionExercises.Any())
                                {
                                    for (int i = 0; i < session.SessionExercises.Count; i++)
                                    {
                                        var ex = session.SessionExercises[i];

                                        table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Exercise));
                                        table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Apparatus?.Name ?? ""));
                                        table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Prop?.Name ?? ""));
                                        table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Spring ?? ""));
                                        table.Cell().Element(x => x.ShowEntire().Padding(4).Text(ex.Comments ?? ""));

                                        //Green line between exercises, but not after the last one
                                        if (i < session.SessionExercises.Count - 1)
                                        {
                                            table.Cell().ColumnSpan(5)
                                                .PaddingVertical(2)
                                                .LineHorizontal(1)
                                                .LineColor("#a2d45e");
                                        }
                                    }
                                }
                                else
                                {
                                    table.Cell().ColumnSpan(5)
                                        .Padding(10)
                                        .AlignCenter()
                                        .Text("No entered exercise data")
                                        .Italic()
                                        .FontColor("#808080");
                                }
                            });
                        });
                    });


                    page.Footer().Row(row =>
                    {
                        row.RelativeItem().Text($"Created: {DateTime.Now:yyyy-MM-dd HH:mm}").FontSize(10).FontColor("#808080");
                        row.RelativeItem().AlignRight().Text(text =>
                        {
                            text.Span("Page ").FontSize(10).FontColor("#808080");
                            text.CurrentPageNumber().FontSize(10).FontColor("#808080");
                            text.Span(" of ").FontSize(10).FontColor("#808080");
                            text.TotalPages().FontSize(10).FontColor("#808080");
                        });
                    });
                });

            }).GeneratePdf();

            return File(pdf, "application/pdf", $"Session_{session.Client.SummaryName}_{session.SessionDate:yyyyMMdd}.pdf");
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



        private async Task<(int totalSessions, Dictionary<string, int> typeCounts, Dictionary<string, double> typePercentages, List<(string Day, int Count)> topDays,
             List<(string Day, int Count)> allDays, List<(string Month, int Count)> topMonths, List<(string Month, int Count)> allMonths, List<(string Equipment, int Count)> topEquipment,
             List<(string Equipment, int Count)> allEquipment, string peakHourRange)> GetAnalytics(IQueryable<Session> sessions)
        {
            int totalSessions = await sessions.CountAsync();

            // Session Types
            var typeCountsList = await sessions
                .GroupBy(s => s.SessionType.Name)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();

            var typeCounts = typeCountsList.ToDictionary(x => x.Key, x => x.Count);

            var typePercentages = typeCounts.ToDictionary(
                x => x.Key,
                x => totalSessions == 0 ? 0 : (double)x.Value / totalSessions * 100
            );

            // Days
            var allDaysOfWeek = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>();

            var daysData = await sessions
                .GroupBy(s => s.SessionDate.DayOfWeek)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();

            var allDays = allDaysOfWeek
                .Select(d => (
                    d.ToString(),
                    daysData.FirstOrDefault(x => x.Key == d)?.Count ?? 0
                ))
                .ToList();

            var topDays = allDays.OrderByDescending(d => d.Item2).Take(3).ToList();

            // Months
            var monthsData = await sessions
                .GroupBy(s => s.SessionDate.Month)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();

            var allMonths = Enumerable.Range(1, 12)
                .Select(m => (
                    CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m),
                    monthsData.FirstOrDefault(x => x.Key == m)?.Count ?? 0
                ))
                .ToList();

            var topMonths = allMonths.OrderByDescending(m => m.Item2).Take(3).ToList();

            // Equipment
            var sessionIds = await sessions.Select(s => s.ID).ToListAsync();

            var sessionExercises = await _context.SessionExercises
                .Where(se => sessionIds.Contains(se.SessionID))
                .Include(se => se.Apparatus)
                .Include(se => se.Prop)
                .ToListAsync();

            var equipmentUsage = sessionExercises
                .Select(se => se.Apparatus?.Name)
                .Concat(sessionExercises.Select(se => se.Prop?.Name))
                .Where(name => !string.IsNullOrEmpty(name))
                .GroupBy(name => name)
                .Select(g => (Equipment: g.Key!, Count: g.Count()))
                .OrderByDescending(g => g.Count)
                .ToList();

            var topEquipment = equipmentUsage.Take(3).ToList();

            // Peak Hour
            var peakHour = await sessions
                .GroupBy(s => s.SessionDate.Hour)
                .Select(g => new { g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .FirstOrDefaultAsync();

            string peakHourRange = peakHour != null
                ? $"{peakHour.Key}:00 - {peakHour.Key + 1}:00"
                : "N/A";

            return (
                totalSessions,
                typeCounts,
                typePercentages,
                topDays,
                allDays,
                topMonths,
                allMonths,
                topEquipment,
                equipmentUsage,
                peakHourRange
            );
        }

        //    private async Task<(int totalSessions, Dictionary<string, int> typeCounts, Dictionary<string, double> typePercentages,
        //List<(string Day, int Count)> topDays, List<(string Day, int Count)> allDays,
        //List<(string Month, int Count)> topMonths, List<(string Month, int Count)> allMonths,
        //List<(string Equipment, int Count)> topEquipment, List<(string Equipment, int Count)> allEquipment,
        //List<(string InstructorName, int Count)> topInstructors)> GetAnalytics(IQueryable<Session> sessions)
        //    {
        //        int totalSessions = await sessions.CountAsync();

        //        // Session Types
        //        var typeCountsList = await sessions
        //            .GroupBy(s => s.SessionType.Name)
        //            .Select(g => new { g.Key, Count = g.Count() })
        //            .ToListAsync();

        //        var typeCounts = typeCountsList.ToDictionary(x => x.Key, x => x.Count);

        //        var typePercentages = typeCounts.ToDictionary(
        //            x => x.Key,
        //            x => totalSessions == 0 ? 0 : (double)x.Value / totalSessions * 100
        //        );

        //        // Days
        //        var allDaysOfWeek = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>();

        //        var daysData = await sessions
        //            .GroupBy(s => s.SessionDate.DayOfWeek)
        //            .Select(g => new { g.Key, Count = g.Count() })
        //            .ToListAsync();

        //        var allDays = allDaysOfWeek
        //            .Select(d => (
        //                d.ToString(),
        //                daysData.FirstOrDefault(x => x.Key == d)?.Count ?? 0
        //            ))
        //            .ToList();

        //        var topDays = allDays.OrderByDescending(d => d.Item2).Take(3).ToList();

        //        // Months
        //        var monthsData = await sessions
        //            .GroupBy(s => s.SessionDate.Month)
        //            .Select(g => new { g.Key, Count = g.Count() })
        //            .ToListAsync();

        //        var allMonths = Enumerable.Range(1, 12)
        //            .Select(m => (
        //                CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m),
        //                monthsData.FirstOrDefault(x => x.Key == m)?.Count ?? 0
        //            ))
        //            .ToList();

        //        var topMonths = allMonths.OrderByDescending(m => m.Item2).Take(3).ToList();

        //        // Equipment
        //        var sessionIds = await sessions.Select(s => s.ID).ToListAsync();

        //        var sessionExercises = await _context.SessionExercises
        //            .Where(se => sessionIds.Contains(se.SessionID))
        //            .Include(se => se.Apparatus)
        //            .Include(se => se.Prop)
        //            .ToListAsync();

        //        var equipmentUsage = sessionExercises
        //            .Select(se => se.Apparatus?.Name)
        //            .Concat(sessionExercises.Select(se => se.Prop?.Name))
        //            .Where(name => !string.IsNullOrEmpty(name))
        //            .GroupBy(name => name)
        //            .Select(g => (Equipment: g.Key!, Count: g.Count()))
        //            .OrderByDescending(g => g.Count)
        //            .ToList();

        //        var topEquipment = equipmentUsage.Take(3).ToList();

        //        // Top Instructors
        //        var topInstructors = await sessions
        //            .GroupBy(s => s.Staff.FormalName)
        //            .Select(g => new { InstructorName = g.Key, Count = g.Count() })
        //            .OrderByDescending(x => x.Count)
        //            .Take(3)
        //            .ToListAsync();

        //        var topInstructorsList = topInstructors.Select(x => (x.InstructorName, x.Count)).ToList();

        //        return (
        //            totalSessions,
        //            typeCounts,
        //            typePercentages,
        //            topDays,
        //            allDays,
        //            topMonths,
        //            allMonths,
        //            topEquipment,
        //            equipmentUsage,
        //            topInstructorsList
        //        );
        //    }

        private IQueryable<Session> GetFilteredSessions(int? StaffID, DateTime? startDate, DateTime? endDate, string? sessionType, string? searchClient)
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

            return sessions;
        }


    }
}

