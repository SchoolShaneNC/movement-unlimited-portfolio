using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;
using MovementUnlimited_Remake.ViewModels;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Numeric;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
namespace MovementUnlimited_Remake.Controllers
{
    [Authorize]
    public class ClientSessionController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public ClientSessionController(MovementUnlimitedContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: ClientSession
        public async Task<IActionResult> Index(int? clientID, DateTime? startDate, DateTime? endDate, int? StaffID, int? page, int? pageSizeID, string? actionButton,
            string? sessionType, string? status, string sortDirection = "desc", string sortField = "SessionDate", bool showArchived = false)
        {
            // Get all semi-private group IDs for this client
            var clientGroupIDs = await _context.Sessions
                .Where(s => s.ClientID == clientID && s.SessionType.Name == "Semi-Private")
                .Select(s => s.GroupID)
                .ToListAsync();

            var sessions = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Where(s => s.ClientID == clientID
                         || (s.SessionType.Name == "Semi-Private" && clientGroupIDs.Contains(s.GroupID)))
                .AsNoTracking();


            // Only show sessions for non-Admin users
            if (!User.IsInRole("Admin"))
            {
                // Get the current user's ID via UserManager
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser != null)
                {
                    // Find the staff record linked to this user
                    var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.ID.ToString() == currentUser.UserName);
                    if (staff != null)
                    {
                        sessions = sessions.Where(s => s.StaffID == staff.ID);
                    }
                }
            }

            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "SessionDate" };

            //Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;

            ViewData["SelectedStaffID"] = StaffID;
            PopulateDropDownLists();

            if (StaffID.HasValue)
            {
                sessions = sessions.Where(p => p.StaffID == StaffID);
                numberFilters++;
            }

            if (startDate.HasValue)
            {
                sessions = sessions.Where(s => s.SessionDate >= startDate.Value);
                numberFilters++;
            }

            if (endDate.HasValue)
            {
                var endOfDay = endDate.Value.Date.AddDays(1);
                sessions = sessions.Where(s => s.SessionDate < endOfDay);
                numberFilters++;
            }

            ViewData["startDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["endDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["ClientID"] = clientID;
            if (numberFilters != 0)
            {
                //Toggle the Open/Closed state of the collapse depending on if we are filtering
                ViewData["Filtering"] = " btn-danger";
                //Show how many filters have been applied
                ViewData["numberFilters"] = "(" + numberFilters.ToString()
                    + " Filter" + (numberFilters > 1 ? "s" : "") + " Applied)";
                //Keep the Bootstrap collapse open
                @ViewData["ShowFilter"] = " show";

            }
            //Before we sort, see if we have called for a change of filtering or sorting
            if (!String.IsNullOrEmpty(actionButton)) //Form Submitted!
            {

                if (sortOptions.Contains(actionButton))//Change of sort is requested
                {
                    if (actionButton == sortField) //Reverse order on same field
                    {
                        sortDirection = sortDirection == "asc" ? "desc" : "asc";
                    }
                    sortField = actionButton;//Sort by the button clicked
                }
            }
            if (sortField == "SessionDate")
            {
                if (sortDirection == "asc")
                {
                    sessions = sessions
                        .OrderBy(p => p.SessionDate);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(p => p.SessionDate);
                }
            }

            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            var client = await _context.Clients.FindAsync(clientID);
            if (client == null)
                return NotFound();

            ViewBag.Client = client;

            //Filter Session Types
            if (!string.IsNullOrEmpty(sessionType) && sessionType != "All")
            {
                sessions = sessions.Where(s => s.SessionType.Name == sessionType);
            }
            ViewData["CurrentSessionType"] = sessionType ?? "All";

            //For Archives
            if (showArchived)
            {
                sessions = sessions.Where(s => s.SessionStatus == SessionStatus.Archived);
            }

            if (!showArchived)
            {
                sessions = sessions.Where(s => s.SessionStatus != SessionStatus.Archived);
            }

            ViewData["ShowArchived"] = showArchived;

            //For incomplete/complete
            if (!showArchived && string.IsNullOrEmpty(status))
            {
                status = "Incomplete";
            }
            if (status == "Complete")
            {
                sessions = sessions.Where(s => s.SessionStatus == SessionStatus.Completed);
                numberFilters++;
            }
            else if (status == "Incomplete")
            {
                sessions = sessions.Where(s => s.SessionStatus == SessionStatus.Incomplete);
                numberFilters++;
            }

            ViewData["CurrentStatus"] = status;

            //Handle Paging
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Session>.CreateAsync(sessions.AsNoTracking(), page ?? 1, pageSize);

            ViewBag.SemiPrivateGroups = pagedData
                .Where(s => s.SessionType.Name == "Semi-Private")
                .GroupBy(s => s.GroupID)
                .Select(g => g.ToList())
                .ToList();

            return View(pagedData);

        }

        // GET: ClientSession/Details/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Prop)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // GET: ClientSession/Create
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Create(Template template, Session session, int clientID)
        {
            {
                var client = await _context.Clients
                    .FirstOrDefaultAsync(c => c.ID == clientID);


                var now = DateTime.Now;
                var vm = new SessionExerciseVM
                {
                    Session = new Session
                    {
                        ClientID = client.ID,
                        SessionStatus = SessionStatus.Completed,
                        Template = template,
                        SessionDate = DateTime.Today
                    },
                    SessionSOAP = new SessionSOAP(),
                    SessionExercises = new List<SessionExercise> { new SessionExercise() }
                };

                //logic so when template is selected, it will select the right session type
                if (template == Template.Physio)
                {
                    vm.Session.SessionTypeID = (int)_context.SessionTypes.FirstOrDefault(st => st.Name == "Physio")?.ID;
                }
                else if (template == Template.Private)
                {
                    vm.Session.SessionTypeID = (int)(_context.SessionTypes.FirstOrDefault(st => st.Name == "Private")?.ID);
                }
                else
                {
                    vm.Session.SessionTypeID = 0;
                }

                ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
                ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs);
                ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
                ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
                ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
                ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
                ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
                ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
                ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));

                return View(vm);
            }
        }


        // POST: ClientSession/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Create(SessionExerciseVM vm, int clientID, string? returnURL = null)
        {

            try
            {

                if (ModelState.IsValid)
                {

                    _context.Add(vm.Session);
                    await _context.SaveChangesAsync();


                    vm.SessionSOAP.SessionID = vm.Session.ID;
                    _context.Add(vm.SessionSOAP);
                    await _context.SaveChangesAsync();


                    // Save exercises
                    foreach (var ex in vm.SessionExercises.Where(e => !string.IsNullOrWhiteSpace(e.Exercise)))
                    {
                        ex.SessionID = vm.Session.ID;
                        _context.Add(ex);

                    }
                    if (!string.IsNullOrEmpty(returnURL))
                        return Redirect(returnURL);
                    await _context.SaveChangesAsync();
                    TempData["ToastMessage"] = "&#10003; Session created successfully!";
                    return RedirectToAction("Index", "ClientSession", new { clientID = clientID });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }

            ViewData["returnURL"] = returnURL;


            foreach (var error in ModelState)
            {
                Console.WriteLine($"{error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
            }

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));

            return View(vm);
        }


        // GET: ClientSession/Edit/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }
            var vm = new SessionExerciseVM
            {
                Session = session,
                SessionSOAP = session.SessionSOAP,
                SessionExercises = session.SessionExercises.ToList()
            };


            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName", session.StaffID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Goals");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "HealthHistory");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "SubjectiveReports");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "ObjectiveFindings");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Plan");
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));

            return View(vm);
        }
        // POST: ClientSession/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, SessionExerciseVM vm, int clientID)
        {
            if (id != vm.Session.ID)
                return NotFound();

            if (!ModelState.IsValid)
                return View(vm);

            //Load existing exercises
            var existingExercises = await _context.SessionExercises
                .Where(e => e.SessionID == vm.Session.ID)
                .AsNoTracking()
                .ToListAsync();

            //Update Session
            _context.Entry(vm.Session).State = EntityState.Modified;

            //Update SOAP
            vm.SessionSOAP.SessionID = vm.Session.ID;
            _context.Entry(vm.SessionSOAP).State = EntityState.Modified;

            //Delete removed exercises
            foreach (var ex in existingExercises)
            {
                if (!vm.SessionExercises.Any(e => e.ID == ex.ID))
                    _context.SessionExercises.Remove(ex);
            }

            foreach (var ex in vm.SessionExercises)
            {
                ex.SessionID = vm.Session.ID;

                _context.Entry(ex).State = ex.ID == 0
                    ? EntityState.Added
                    : EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            TempData["ToastMessage"] = "&#10003; Session updated successfully!";
            return RedirectToAction("Index", "ClientSession", new { clientId = clientID });

        }


        // GET: Sessions/Archive/5
        [HttpGet]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Archive(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionExercises)
                    .ThenInclude(se => se.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(se => se.Prop)
                .FirstOrDefaultAsync(s => s.ID == id);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: Sessions/Archive/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id, int? clientID, string? sessionType, string? status,
            DateTime? startDate, DateTime? endDate, int? StaffID, bool showArchived = false)
        {
            var session = await _context.Sessions.FindAsync(id);

            if (session == null)
            {
                return NotFound();
            }

            session.SessionStatus = SessionStatus.Archived;
            _context.Update(session);
            await _context.SaveChangesAsync();

            TempData["ToastMessage"] = "&#10003; Session archived successfully.";

            return RedirectToAction("Index", new
            {
                clientID,
                sessionType,
                status,
                startDate,
                endDate,
                StaffID,
                showArchived
            });
        }

        // GET: Sessions/Cancel/5
        [HttpGet]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .FirstOrDefaultAsync(s => s.ID == id);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: Sessions/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, int? clientID, string? sessionType, string? status,
            DateTime? startDate, DateTime? endDate, int? StaffID, bool showArchived = false)
        {
            var session = await _context.Sessions.FindAsync(id);

            if (session == null)
            {
                return NotFound();
            }

            session.SessionStatus = SessionStatus.Cancelled;
            session.IsCancelled = true; // only if you have this field
            _context.Update(session);
            await _context.SaveChangesAsync();

            TempData["ToastMessage"] = "&#10003; Session cancelled successfully.";

            return RedirectToAction("Index", new
            {
                clientID,
                sessionType,
                status,
                startDate,
                endDate,
                StaffID,
                showArchived
            });
        }

        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> CancelSemiPrivate(int? id, string? returnURL = null)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sessions = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.Staff)
                .Where(s => s.GroupID == id)
                .ToListAsync();

            if (!sessions.Any())
            {
                return NotFound();
            }

            ViewData["returnURL"] = returnURL ?? Request.Headers["Referer"].ToString();

            return View(sessions);
        }

        [HttpPost, ActionName("CancelSemiPrivate")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> CancelSemiPrivateConfirmed(int id, string? returnURL = null)
        {
            var sessions = await _context.Sessions
                .Where(s => s.GroupID == id)
                .ToListAsync();

            if (!sessions.Any())
            {
                return NotFound();
            }

            foreach (var session in sessions)
            {
                session.IsCancelled = true;
                session.SessionStatus = SessionStatus.Cancelled;
            }

            await _context.SaveChangesAsync();

            TempData["ToastMessage"] = "&#10003; Semi-private session cancelled successfully!";

            if (!string.IsNullOrEmpty(returnURL))
            {
                return Redirect(returnURL);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: ClientSession/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: ClientSession/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session != null)
            {
                _context.Sessions.Remove(session);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.ID == id);
        }

        [HttpGet]
        [Authorize(Roles = "Admin, Supervisor")]
        public IActionResult DownloadTemplate()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files/Template.xlsx");

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            return PhysicalFile(filePath, contentType, "SessionTemplate.xlsx");
        }

        // Insert to database from multiple Excel files
        [HttpPost]
        public async Task<IActionResult> InsertFromExcel(List<IFormFile> theExcel, int clientID, int sessionTypeID)
        {
            Debug.WriteLine($"sessionTypeID = {sessionTypeID}");
            Debug.WriteLine("HIT InsertFromExcel");
            Debug.WriteLine($"sessionTypeID = {sessionTypeID}");


            string feedBack = string.Empty;
            int successCount = 0;
            int errorCount = 0;

            if (theExcel == null || theExcel.Count == 0)
            {
                TempData["Feedback"] = "No files uploaded. Nothing to import.";
                return RedirectToAction(nameof(Index), new
                {
                    clientID,
                    sessionType = "All",
                    status = "Incomplete",
                    showArchived = false
                });
            }

            foreach (var file in theExcel)
            {
                if (file == null || file.Length == 0)
                {
                    errorCount++;
                    continue;
                }

                try
                {
                    ExcelPackage excel;
                    using (var memoryStream = new MemoryStream())
                    {
                        await file.CopyToAsync(memoryStream);
                        excel = new ExcelPackage(memoryStream);
                    }

                    var workSheet = excel.Workbook.Worksheets[0];
                    var end = workSheet.Dimension.End;

                    // safer header check
                    if (!workSheet.Cells[1, 1].Text.ToLower().Contains("admin"))
                    {
                        feedBack += "Error: Incorrect template format.<br />";
                        errorCount++;
                        continue;
                    }

                    var session = new Session
                    {
                        ClientID = clientID,
                        SessionTypeID = sessionTypeID,
                        SessionSOAP = new SessionSOAP(),
                        SessionExercises = new List<SessionExercise>(),

                        //fix not apearing bug
                        SessionStatus = SessionStatus.Completed
                    };

                    var sessionType = _context.SessionTypes
                        .FirstOrDefault(st => st.ID == sessionTypeID);

                    if (sessionType != null)
                    {
                        session.Template = sessionType.Name switch
                        {
                            "Physio" => Template.Physio,
                            "Semi-Private" => Template.SemiPrivate,
                            _ => Template.Private
                        };
                    }

                    // staff lookup
                    string fullName = workSheet.Cells[8, 2].Text.Trim();

                    var staff = _context.Staffs
                        .FirstOrDefault(s => fullName.Contains(s.FirstName) && fullName.Contains(s.LastName));

                    if (staff == null)
                    {
                        feedBack += "Error: Staff not found.<br />";
                        errorCount++;
                        continue;
                    }

                    session.StaffID = staff.ID;

                    // --- BASIC FIELDS ---
                    session.AdminNote = workSheet.Cells[1, 2].Text;
                    session.AdminInitial = workSheet.Cells[2, 2].Text;
                    session.IsPaid = workSheet.Cells[1, 5].Text.ToLower() == "true";

                    session.SessionDate = workSheet.Cells[9, 2].GetValue<DateTime>();

                    // SOAP
                    session.SessionSOAP.Goals = workSheet.Cells[10, 2].Text;
                    session.SessionSOAP.HealthHistory = workSheet.Cells[12, 2].Text;
                    session.SessionSOAP.GeneralComments = workSheet.Cells[14, 2].Text;
                    session.SessionSOAP.SubjectiveReports = workSheet.Cells[16, 2].Text;
                    session.SessionSOAP.ObjectiveFindings = workSheet.Cells[21, 2].Text;
                    session.SessionSOAP.Plan = workSheet.Cells[24, 2].Text;

                    // --- EXERCISES ---
                    string lastApparatus = "";

                    for (int row = 30; row <= end.Row; row++)
                    {
                        string apparatusName = workSheet.Cells[row, 1].Text.Trim();
                        string propName = workSheet.Cells[row, 2].Text.Trim();
                        string exerciseName = workSheet.Cells[row, 3].Text.Trim();

                        if (string.IsNullOrWhiteSpace(exerciseName))
                            continue;

                        if (!string.IsNullOrWhiteSpace(apparatusName))
                            lastApparatus = apparatusName;

                        if (string.IsNullOrWhiteSpace(lastApparatus))
                            continue;

                        var apparatus = _context.Apparatuses
                            .FirstOrDefault(a => a.Name == lastApparatus)
                            ?? new Apparatus { Name = lastApparatus };

                        if (apparatus.ID == 0)
                            _context.Apparatuses.Add(apparatus);

                        var prop = _context.Props
                            .FirstOrDefault(p => p.Name == propName)
                            ?? new Prop { Name = propName };

                        if (prop.ID == 0)
                            _context.Props.Add(prop);

                        session.SessionExercises.Add(new SessionExercise
                        {
                            Apparatus = apparatus,
                            Prop = prop,
                            Exercise = exerciseName,
                            Spring = workSheet.Cells[row, 4].Text,
                            Comments = workSheet.Cells[row, 5].Text
                        });
                    }

                    _context.Sessions.Add(session);
                    successCount++;
                }
                catch (Exception ex)
                {
                    errorCount++;
                    feedBack += $"Error: {ex.Message}<br />";
                }
            }

            await _context.SaveChangesAsync();

            feedBack += $"✔ Imported {successCount} file(s).<br />";
            if (errorCount > 0)
                feedBack += $"✖ {errorCount} failed.<br />";

            if (successCount > 0)
            {
                TempData["ToastMessage"] = $"✔ Imported {successCount} file(s).";
            }

            if (errorCount > 0)
            {
                TempData["Feedback"] = $"✖ {errorCount} failed.<br />" + feedBack;
            }

            return RedirectToAction(nameof(Index), new
            {
                clientID,
                sessionType = "All",
                status = "Complete",
                showArchived = false
            });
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

                    page.Header().AlignCenter().Text("Session Report").FontSize(20).Bold();

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#624b78").Padding(4).Text("Name").FontColor("#FFFFFF").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Description").FontColor("#FFFFFF").Bold();
                            });

                            table.Cell().BorderBottom(1).Padding(5).Text("Client Name");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.Client.SummaryName);
                            table.Cell().BorderBottom(1).Padding(5).Text("Staff Name");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.Staff.FormalName);
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Date");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionDate.ToString("MMMM dd, yyyy"));
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Status");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionStatus);
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Type");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionType.Name);
                            table.Cell().BorderBottom(1).Padding(5).Text("Admin Note");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.AdminNote);
                            table.Cell().BorderBottom(1).Padding(5).Text("Admin Initial");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.AdminInitial);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Paid");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsPaid ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Cancelled");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsCancelled ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Session Per Week");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionPerWeek);
                            table.Cell().BorderBottom(1).Padding(5).Text("Has Next Appointment");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.HasNextAppointment ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Has Comm Progress");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.HasCommProgress ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Referred Externally");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsReferredExternally ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Referred By");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.ReferredBy);
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Ready To Progress");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsReadyToProgress ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Course Correction Need");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsCourseCorrectionNeed ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Is Team Consult");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.IsTeamConsult ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Ongoing Amount Used");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.OngoingAmountUsed);
                            table.Cell().BorderBottom(1).Padding(5).Text("Insurance Company");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.InsuranceCompany);
                            table.Cell().BorderBottom(1).Padding(5).Text("Coverage Amount Per Year");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CoverageAmountPerYear);
                            table.Cell().BorderBottom(1).Padding(5).Text("PhysioTherapist");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.PhysioTherapist);
                            table.Cell().BorderBottom(1).Padding(5).Text("Coverage Resets");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CoverageResets);
                            table.Cell().BorderBottom(1).Padding(5).Text("Coverage Shared");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CoverageShared);
                            table.Cell().BorderBottom(1).Padding(5).Text("Had Communication With Physio?");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.HasCommWithPhysio ? "Yes" : "No");
                            table.Cell().BorderBottom(1).Padding(5).Text("Communication with Physio by:");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.CommWithPhysio);
                            table.Cell().BorderBottom(1).Padding(5).Text("Goals");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.Goals);
                            table.Cell().BorderBottom(1).Padding(5).Text("Health History");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.HealthHistory);
                            table.Cell().BorderBottom(1).Padding(5).Text("General Comments");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.GeneralComments);
                            table.Cell().BorderBottom(1).Padding(5).Text("Subjective Reports");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.SubjectiveReports);
                            table.Cell().BorderBottom(1).Padding(5).Text("Objective Findings");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.ObjectiveFindings);
                            table.Cell().BorderBottom(1).Padding(5).Text("Plan");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.Plan);
                            table.Cell().BorderBottom(1).Padding(5).Text("General Comments");
                            table.Cell().BorderBottom(1).Padding(5).Text(session.SessionSOAP.GeneralComments);

                        });
                        column.Item().PaddingVertical(15);

                        // -------- SECOND TABLE (Exercises) --------
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("#624b78").Padding(4).Text("Exercise").FontColor("#FFFFFF").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Apparatus").FontColor("#FFFFFF").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Prop").FontColor("#FFFFFF").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Spring").FontColor("#FFFFFF").Bold();
                                header.Cell().Background("#624b78").Padding(4).Text("Comments").FontColor("#FFFFFF").Bold();
                            });

                            foreach (var ex in session.SessionExercises)
                            {
                                table.Cell().Padding(4).Text(ex.Exercise);
                                table.Cell().Padding(4).Text(ex.Apparatus?.Name ?? "");
                                table.Cell().Padding(4).Text(ex.Prop?.Name ?? "");
                                table.Cell().Padding(4).Text(ex.Spring);
                                table.Cell().Padding(4).Text(ex.Comments);
                            }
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

        private SelectList StaffSelectList(int? id)
        {
            var dQuery = from d in _context.Staffs
                         orderby d.LastName, d.FirstName
                         select d;
            return new SelectList(dQuery, "ID", "FormalName", id);
        }
        private void PopulateDropDownLists(Session? session = null)
        {
            ViewData["StaffID"] = StaffSelectList(session?.StaffID);
        }
    }
}
