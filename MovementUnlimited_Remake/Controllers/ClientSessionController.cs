using Microsoft.AspNetCore.Authorization;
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

        public ClientSessionController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: ClientSession
        public async Task<IActionResult> Index(int? clientID, DateTime? startDate, DateTime? endDate, int? StaffID, int? page, int? pageSizeID, string? actionButton, string? sessionType, string sortDirection = "desc", string sortField = "SessionDate", bool showArchived = false)
        {
            // 1️⃣ Get all semi-private group IDs for this client
            var semiPrivateGroupIDs = await _context.Sessions
                .Where(s => s.ClientID == clientID && s.SessionType.Name == "Semi-Private")
                .Select(s => s.GroupID)
                .Distinct()
                .ToListAsync();

            // 2️⃣ Get all sessions for this client OR any sessions in the same semi-private groups
            var sessions = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Where(s => s.ClientID == clientID
                            || (s.SessionType.Name == "Semi-Private" && semiPrivateGroupIDs.Contains(s.GroupID)))
                .AsNoTracking();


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

            if (!string.IsNullOrEmpty(sessionType) && sessionType != "All")
            {
                sessions = sessions.Where(s => s.SessionType.Name == sessionType);
                numberFilters++;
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
        public async Task<IActionResult> Create(SessionExerciseVM vm, int clientID)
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

                    await _context.SaveChangesAsync();
                    TempData["ToastMessage"] = "&#10003; Session created successfully!";
                    return RedirectToAction("Index", "ClientSession", new { clientId = clientID });

                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }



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

        //Insert to database from Excel file
        [HttpPost]
        public async Task<IActionResult> InsertFromExcel(IFormFile theExcel, int clientID)
        {
            string feedBack = string.Empty;
            if (theExcel == null || theExcel.Length == 0)
            {
                // No file uploaded — just return a friendly message
                feedBack = "No file uploaded. Nothing to import.";
                TempData["Feedback"] = feedBack;
                return RedirectToAction(nameof(Index), new { clientID });
            }

            if (theExcel != null)
            {
                string mimeType = theExcel.ContentType;
                long fileLength = theExcel.Length;

                if (!(mimeType == "" || fileLength == 0)) //File exists
                {
                    if (mimeType.Contains("excel") || mimeType.Contains("spreadsheet"))
                    {
                        ExcelPackage excel;
                        using (var memoryStream = new MemoryStream())
                        {
                            await theExcel.CopyToAsync(memoryStream);
                            excel = new ExcelPackage(memoryStream);
                        }

                        var workSheet = excel.Workbook.Worksheets[0];
                        var start = workSheet.Dimension.Start;
                        var end = workSheet.Dimension.End;
                        int successCount = 0;
                        int errorCount = 0;

                        //Check header
                        if (workSheet.Cells[1, 1].Text.Trim().ToLower() == "admin notes")
                        {
                            Session session = new Session();
                            session.ClientID = clientID;
                            session.SessionTypeID = 1;
                            session.SessionSOAP = new SessionSOAP();
                            session.SessionExercises = new List<SessionExercise>();
                            string fullName = workSheet.Cells[8, 2].Text.Trim();
                            var names = fullName.Split(' ');
                            string firstName = names[0];
                            string lastName = names.Length > 1 ? names[1] : "";

                            var staff = _context.Staffs
                                .FirstOrDefault(s => fullName.Contains(s.FirstName) && fullName.Contains(s.LastName));

                            if (staff == null)
                                throw new Exception("Staff not found in database.");

                            session.StaffID = staff.ID;

                            try
                            {
                                session.AdminNote = workSheet.Cells[1, 2].Text;
                                session.IsPaid = workSheet.Cells[1, 5].Text.ToLower() == "true";
                                session.AdminInitial = workSheet.Cells[2, 2].Text;

                                session.HasNextAppointment = workSheet.Cells[4, 1].Text.ToLower() == "true";
                                session.HasCommProgress = workSheet.Cells[5, 1].Text.ToLower() == "true";
                                session.IsReferredExternally = workSheet.Cells[6, 1].Text.ToLower() == "true";

                                session.IsReadyToProgress = workSheet.Cells[4, 3].Text.ToLower() == "true";
                                session.IsCourseCorrectionNeed = workSheet.Cells[5, 3].Text.ToLower() == "true";
                                session.IsTeamConsult = workSheet.Cells[6, 3].Text.ToLower() == "true";

                                session.ReferredBy = workSheet.Cells[7, 2].Text;
                                session.HasCommWithPhysio = workSheet.Cells[8, 3].Text.ToLower() == "true";
                                string commText = workSheet.Cells[8, 5].Text;

                                if (Enum.TryParse(commText, true, out CommWithPhysio comm))
                                {
                                    session.CommWithPhysio = comm;
                                }

                                //session.Staff.FirstName = workSheet.Cells[8, 2].Text;
                                session.SessionDate = workSheet.Cells[9, 2].GetValue<DateTime>();

                                int sessionPerWeek;
                                if (int.TryParse(workSheet.Cells[9, 4].Text, out sessionPerWeek))
                                    session.SessionPerWeek = sessionPerWeek;

                                session.SessionSOAP.Goals = workSheet.Cells[10, 2].Text;
                                session.SessionSOAP.HealthHistory = workSheet.Cells[12, 2].Text;
                                session.SessionSOAP.GeneralComments = workSheet.Cells[14, 2].Text;
                                session.SessionSOAP.SubjectiveReports = workSheet.Cells[16, 2].Text;
                                session.SessionSOAP.ObjectiveFindings = workSheet.Cells[21, 2].Text;
                                session.SessionSOAP.Plan = workSheet.Cells[24, 2].Text;

                                int gearBar;
                                if (int.TryParse(workSheet.Cells[27, 1].Text, out gearBar))
                                    session.GearBar = gearBar;

                                int stopper;
                                if (int.TryParse(workSheet.Cells[27, 3].Text, out stopper))
                                    session.StopperSetting = stopper;

                                session.HeadRest = workSheet.Cells[24, 5].Text;
                                string strapText = workSheet.Cells[24, 7].Text;

                                if (Enum.TryParse(strapText, true, out StrapHandle strap))
                                {
                                    session.StrapHandle = strap;
                                }

                                session.HasTowel = workSheet.Cells[28, 1].Text.ToLower() == "true";
                                session.HasPosturePillow = workSheet.Cells[28, 3].Text.ToLower() == "true";
                                session.HasHeadPad = workSheet.Cells[28, 5].Text.ToLower() == "true";
                                session.HasRubberPads = workSheet.Cells[28, 7].Text.ToLower() == "true";

                                //Multiple Exercises
                                for (int row = 30; row <= end.Row; row++)
                                {
                                    //Skip empty exercise rows
                                    if (string.IsNullOrWhiteSpace(workSheet.Cells[row, 1].Text))
                                        continue;

                                    string apparatusName = workSheet.Cells[row, 1].Text;
                                    string propName = workSheet.Cells[row, 2].Text;
                                    string exerciseName = workSheet.Cells[row, 3].Text;
                                    string spring = workSheet.Cells[row, 4].Text;
                                    string comments = workSheet.Cells[row, 5].Text;

                                    var apparatus = _context.Apparatuses.FirstOrDefault(a => a.Name == apparatusName);
                                    if (apparatus == null)
                                    {
                                        apparatus = new Apparatus { Name = apparatusName };
                                        _context.Apparatuses.Add(apparatus);
                                        _context.SaveChanges();
                                    }

                                    var prop = _context.Props.FirstOrDefault(p => p.Name == propName);
                                    if (prop == null)
                                    {
                                        prop = new Prop { Name = propName };
                                        _context.Props.Add(prop);
                                        _context.SaveChanges();
                                    }

                                    //Create the SessionExercise
                                    SessionExercise exercise = new SessionExercise
                                    {
                                        ApparatusID = apparatus.ID,
                                        PropID = prop.ID,
                                        Exercise = exerciseName,
                                        Spring = spring,
                                        Comments = comments
                                    };

                                    session.SessionExercises.Add(exercise);
                                }

                                _context.Sessions.Add(session);
                                _context.SaveChanges();
                                successCount++;
                            }
                            catch (DbUpdateException dex)
                            {
                                errorCount++;
                                if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed"))
                                    feedBack += "Error: Session record was rejected as a duplicate.<br />";
                                else
                                    feedBack += "Error: Session record caused a database error.<br />";

                                if (_context.Entry(session).State != EntityState.Detached)
                                    _context.Remove(session);
                            }
                            catch (Exception ex)
                            {
                                errorCount++;
                                if (ex.GetBaseException().Message.Contains("correct format"))
                                    feedBack += "Error: Session record was rejected because it was not in the correct format.<br />";
                                else
                                    feedBack += "Error: Session record caused an error.<br />";
                            }
                            feedBack += "&#10003; Successfully imported " + (successCount).ToString() +
                                        " record.";
                        }
                        else
                        {
                            feedBack = "Error: You may have selected the wrong file to upload.<br /> " +
                                       "Remember, you must have the heading 'Admin Notes' in the first cell of the first row.";
                        }
                    }
                    else
                    {
                        feedBack = "Error: That file is not an Excel spreadsheet.";
                    }
                }
                else
                {
                    feedBack = "Error: file appears to be empty";
                }
            }
            else
            {
                feedBack = "Error: No file uploaded";
            }

            TempData["Feedback"] = feedBack + "<br />";
            TempData["ToastMessage"] = "&#10003; Excel File uploaded successfully!";
            return RedirectToAction(nameof(Index), new { clientID });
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
