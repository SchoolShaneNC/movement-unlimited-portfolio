using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;
<<<<<<< Updated upstream
using OfficeOpenXml;
=======
>>>>>>> Stashed changes
using MovementUnlimited_Remake.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    public class SessionController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;

        public SessionController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: Session
        public async Task<IActionResult> Index(string? SearchString, DateTime? startDate, DateTime? endDate, int? ClientID,
            int? StaffID, int? page, int? pageSizeID,
            string? actionButton, string sortDirection = "asc", string sortField = "Client.FirstName")
        {
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "SessionDate", "Client.SummaryName" };

            //Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;
            //Then in each "test" for filtering, add to the count of Filters applied

            PopulateDropDownLists();

            var sessions = _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .AsNoTracking();

            if (!String.IsNullOrEmpty(SearchString))
            {
                string search = SearchString.ToUpper();

                sessions = sessions.Where(p =>
                    p.Client.FirstName.ToUpper().StartsWith(search));
                numberFilters++;
            }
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
            //Give feedback about the state of the filters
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
                page = 1;//Reset page to start

                if (sortOptions.Contains(actionButton))//Change of sort is requested
                {
                    if (actionButton == sortField) //Reverse order on same field
                    {
                        sortDirection = sortDirection == "asc" ? "desc" : "asc";
                    }
                    sortField = actionButton;//Sort by the button clicked
                }
            }
            //Now we know which field and direction to sort by
            if (sortField == "Client.SummaryName")
            {
                if (sortDirection == "asc")
                {
                    sessions = sessions
                        .OrderBy(w => w.Client.FirstName)
                        .ThenBy(w => w.Client.LastName);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(p => p.Client.FirstName)
                        .ThenByDescending(p => p.Client.LastName);
                }
            }
            else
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

            /*            var movementUnlimitedContext = _context.Sessions
                            .Include(s => s.Staff)
                            .Include(s => s.Client)
                            .Include(s => s.SessionType);
                        return View(await movementUnlimitedContext.ToListAsync());*/
            //Handle Paging
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Session>.CreateAsync(sessions.AsNoTracking(), page ?? 1, pageSize);

            return View(pagedData);

        }
        // GET: Session/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.SessionExercises)
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Apparatus)
                .Include(s => s.SessionExercises)
                    .ThenInclude(e => e.Prop)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // GET: Session/Create
        public IActionResult Create()
        {
<<<<<<< Updated upstream
=======

>>>>>>> Stashed changes
            {
                var vm = new SessionExerciseVM
                {
                    Session = new Session
                    {
<<<<<<< Updated upstream
                        //Template = template,
                        SessionDate = DateTime.Today
                    },
                    SessionSOAP = new SessionSOAP(),
                    SessionExercises = new List<SessionExercise> { new SessionExercise()}
=======
                        SessionDate = DateTime.Today
                    },
                    SessionSOAP = new SessionSOAP(),
                    SessionExercises = new List<SessionExercise> { new SessionExercise() }
>>>>>>> Stashed changes
                };
                ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
                ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs);
                ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
                ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
<<<<<<< Updated upstream
                ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
                ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
                ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
                ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
                ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
=======

>>>>>>> Stashed changes
                return View(vm);
            }
        }


        [HttpPost]
        public async Task<IActionResult> InsertFromExcel(IFormFile theExcel)
        {
            string feedBack = string.Empty;

            if (theExcel != null)
            {
                string mimeType = theExcel.ContentType;
                long fileLength = theExcel.Length;

                if (!(mimeType == "" || fileLength == 0)) // File exists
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

                        // Check header
                        if (workSheet.Cells[1, 1].Text == "Admin Notes")
                        {
                            Session session = new Session();
                            session.Staff = new Staff();
                            session.SessionSOAP = new SessionSOAP();
                            session.SessionExercises = new List<SessionExercise>();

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
                                //session.HasCommWithPhysio = workSheet.Cells[8, 3].Text.ToLower() == "true";
                                //session.CommWithPhysio = workSheet.Cells[8, 5].Text;

                                session.Staff.FirstName = workSheet.Cells[8, 2].Text;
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
                                //session.StrapHandle = workSheet.Cells[24, 7].Text;

                                session.HasTowel = workSheet.Cells[28, 1].Text.ToLower() == "true";
                                session.HasPosturePillow = workSheet.Cells[28, 3].Text.ToLower() == "true";
                                session.HasHeadPad = workSheet.Cells[28, 5].Text.ToLower() == "true";
                                session.HasRubberPads = workSheet.Cells[28, 7].Text.ToLower() == "true";

                                // --- Multiple Exercises ---
                                //for (int row = 30; row <= end.Row; row++)
                                //{ 
                                //    // Skip empty exercise rows
                                //    if (string.IsNullOrWhiteSpace(workSheet.Cells[row, 1].Text))
                                //        continue;

                                //    SessionExercise exercise = new SessionExercise
                                //    {
                                //        Apparatus = workSheet.Cells[row, 1].Text,
                                //        Prop = workSheet.Cells[row, 2].Text,
                                //        Exercise = workSheet.Cells[row, 3].Text,
                                //        Spring = workSheet.Cells[row, 4].Text,
                                //        Comments = workSheet.Cells[row, 5].Text
                                //    };

                                //    session.SessionExercises.Add(exercise);
                                //}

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

                            feedBack += "Finished Importing " + (successCount + errorCount).ToString() +
                                        " Records with " + successCount.ToString() + " inserted and " +
                                        errorCount.ToString() + " rejected";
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

            return RedirectToAction(nameof(Index));
        }
        // POST: Session/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionExerciseVM vm)
        {

            try
            {

                if (ModelState.IsValid)
                {
<<<<<<< Updated upstream
                    // Create Session
                    _context.Add(vm.Session);
                    await _context.SaveChangesAsync();

                    // Create SOAP (dependent)
                    vm.SessionSOAP.SessionID = vm.Session.ID;
                    _context.Add(vm.SessionSOAP);
                    await _context.SaveChangesAsync();


                    // Save exercises
                    foreach (var ex in vm.SessionExercises.Where(e => !string.IsNullOrWhiteSpace(e.Exercise)))
                    {
                        ex.SessionID = vm.Session.ID;
                        _context.Add(ex);

                    }

=======
                    // Attach SOAP
                    // Attach SOAP
                    vm.Session.SessionSOAP = vm.SessionSOAP;

                    _context.Add(vm.Session);
>>>>>>> Stashed changes
                    await _context.SaveChangesAsync();

                    // Save exercises
                    foreach (var ex in vm.SessionExercises.Where(e => !string.IsNullOrWhiteSpace(e.Exercise)))
                    {
                        ex.SessionID = vm.Session.ID;
                        _context.Add(ex);
                    }

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));

                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }
<<<<<<< Updated upstream

            if (ViewBag.PropID == null)
            {
                throw new Exception("PropID is null");
            }

            foreach (var error in ModelState)
            {
                Console.WriteLine($"{error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
            }
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
            foreach (var ex in vm.SessionExercises)
            {
                Console.WriteLine($"Exercise: {ex.Exercise}, ApparatusID: {ex.ApparatusID}, PropID: {ex.PropID}");
            }
=======
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Goals");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "HealthHistory");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "SubjectiveReports");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "ObjectiveFindings");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Plan");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID", "Exercise");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID", "Apparatus");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID", "Spring");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID", "Prop");
            ViewData["SessionExerciseID"] = new SelectList(_context.SessionExercises, "ID", "Comments");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
>>>>>>> Stashed changes
            return View(vm);
        }


        // GET: Session/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.SessionExercises)
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.SessionExercises)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }
<<<<<<< Updated upstream
            var vm = new SessionExerciseVM
            {
                Session = session,
                SessionSOAP = session.SessionSOAP,
                SessionExercises = session.SessionExercises.ToList()
            };

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName", session.StaffID);
=======
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
>>>>>>> Stashed changes
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Goals");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "HealthHistory");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "SubjectiveReports");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "ObjectiveFindings");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Plan");
<<<<<<< Updated upstream
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));

            return View(vm);
=======
            return View(session);
>>>>>>> Stashed changes
        }

        // POST: Session/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
<<<<<<< Updated upstream
        public async Task<IActionResult> Edit(int id, SessionExerciseVM vm)
=======
        public async Task<IActionResult> Edit(int id, [Bind("ID,SessionDate,SessionStatus,SessionTypeID,AdminNote,AdminInitial,IsPaid,IsCancelled,SessionPerWeek,HasNextAppointment,HasCommProgress,IsReferredExternally,ReferredBy,IsReadyToProgress,IsCourseCorrectionNeed,IsTeamConsult,OngoingAmountUsed,InsuranceCompany,CoverageAmountPerYear,PhysioTherapist,CoverageResets,CoverageShared,CommWithPhysio,SessionSOAPID,Goals,HealthHistory,GeneralComments,SubjectiveReports,ObjectiveFindings,Plan,GearBar,StopperSetting,HeadRest,StrapHandle,HasTowel,HasPosturePillow,HasHeadPad,HasRubberPads,ClientID,StaffID")] Session session, SessionSOAP sessionSOAP)
>>>>>>> Stashed changes
        {
            if (id != vm.Session.ID)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
<<<<<<< Updated upstream
                    // Update session
                    _context.Update(vm.Session);
                    await _context.SaveChangesAsync();

                    // Update SOAP
                    vm.SessionSOAP.SessionID = vm.Session.ID;
                    _context.Update(vm.SessionSOAP);
                    await _context.SaveChangesAsync();

                    var existingExercises = _context.SessionExercises
                        .Where(e => e.SessionID == vm.Session.ID).ToList();

                    // Delete removed exercises
                    foreach (var ex in existingExercises)
=======
                    session.SessionSOAP = sessionSOAP;
                    _context.Update(session);
                    await _context.SaveChangesAsync();


                    foreach (var exercise in session.SessionExercises)
                    {
                        exercise.SessionID = session.ID; // link exercise to this session
                        if (exercise.ID == 0) _context.Add(exercise);
                        else _context.Update(exercise);
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExists(session.ID))
>>>>>>> Stashed changes
                    {
                        if (!vm.SessionExercises.Any(e => e.ID == ex.ID))
                            _context.SessionExercises.Remove(ex);
                    }

                    // Add or update exercises
                    foreach (var ex in vm.SessionExercises)
                    {
                        ex.SessionID = vm.Session.ID;

                        if (ex.ID == 0)
                            _context.SessionExercises.Add(ex); // new
                        else
                            _context.SessionExercises.Update(ex); // existing
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));

                }
            }
<<<<<<< Updated upstream
            catch (DbUpdateConcurrencyException)
            {
                if (!SessionExists(vm.Session.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
=======
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
>>>>>>> Stashed changes
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Goals");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "HealthHistory");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "SubjectiveReports");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "ObjectiveFindings");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Plan");
<<<<<<< Updated upstream
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
            return View(vm);
=======
            return View(session);
>>>>>>> Stashed changes
        }

        // GET: Session/Delete/5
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

        // POST: Session/Delete/5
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
        private void PopulateDropDownLists(Session? session = null)
        {
            ViewData["StaffID"] = StaffSelectList(session?.StaffID);
            ViewData["ClientID"] = ClientSelectList(session?.ClientID);
        }
        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.ID == id);
        }

    }
}
