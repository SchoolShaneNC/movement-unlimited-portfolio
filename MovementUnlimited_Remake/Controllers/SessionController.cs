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
    [Authorize(Roles = "Admin, Supervisor")]
    public class SessionController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public SessionController(MovementUnlimitedContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Session
        public async Task<IActionResult> Index(string? SearchFullName, DateTime? startDate, DateTime? endDate, int? clientID,
            int? StaffID, int? page, int? pageSizeID, string? actionButton, string? sessionType,
            string? status, string sortDirection = "desc", string sortField = "SessionDate", bool showArchived = false)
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

            // Hide cancelled sessions from non-admins
            if (!User.IsInRole("Admin"))
            {
                sessions = sessions.Where(s => !s.IsCancelled);
            }

            if (!string.IsNullOrEmpty(SearchFullName))
            {
                var parts = SearchFullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 1)
                {
                    string term = parts[0].Trim().ToLower();

                    if (term.Length == 1)
                    {
                        //Initial search
                        sessions = sessions.Where(s =>
                            s.Client.FirstName.ToLower().StartsWith(term) ||
                            s.Client.LastName.ToLower().StartsWith(term)
                        );
                    }
                    else
                    {
                        //Full name search
                        sessions = sessions.Where(s =>
                            s.Client.FirstName.ToLower().Contains(term) ||
                            s.Client.LastName.ToLower().Contains(term)
                        );
                    }
                }
                else if (parts.Length >= 2)
                {
                    string firstPart = parts[0].Trim().ToLower();
                    string lastPart = parts[1].Trim().ToLower();

                    sessions = sessions.Where(s =>
                        //First name: full or initial
                        (firstPart.Length == 1
                            ? s.Client.FirstName.ToLower().StartsWith(firstPart)
                            : s.Client.FirstName.ToLower().Contains(firstPart)
                        )
                        &&
                        //Last name: full or initial
                        (lastPart.Length == 1
                            ? s.Client.LastName.ToLower().StartsWith(lastPart)
                            : s.Client.LastName.ToLower().Contains(lastPart)
                        )
                    );
                }

                numberFilters++;
            }

            ViewData["startDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["endDate"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["ClientID"] = clientID;
            //if (StaffID.HasValue)
            //{
            //    sessions = sessions.Where(p => p.StaffID == StaffID);
            //    numberFilters++;
            //}
            if (StaffID.HasValue && User.IsInRole("Admin"))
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

        // GET: Session/Details/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Details(int? id, string? sessionType)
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
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            ViewData["CurrentSessionType"] = sessionType;
            return View(session);
        }

        // GET: Session/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Template template, Session session)
        {
            {

                var now = DateTime.Now;
                var vm = new AdminOnlyVM
                {
                    Session = new Session
                    {
                        SessionStatus = SessionStatus.Incomplete,
                        Template = template,
                        SessionDate = DateTime.Today

                    }
                    //SessionSOAP = new SessionSOAP(),
                    //SessionExercises = new List<SessionExercise> { new SessionExercise()
                    //}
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


        // POST: Session/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(AdminOnlyVM vm)
        {

            try
            {

                if (ModelState.IsValid)
                {
                    _context.Add(vm.Session);
                    await _context.SaveChangesAsync();

                    var soap = new SessionSOAP { SessionID = vm.Session.ID };
                    _context.Add(soap);
                    await _context.SaveChangesAsync();

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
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

        //GET: Session/CreateSemiPrivate
        [Authorize(Roles = "Admin, Supervisor")]
        public IActionResult CreateSemiPrivate(Template template)
        {
            var vm = new SemiPrivateVM
            {
                Sessions = new List<SessionExerciseVM>
                {
                new SessionExerciseVM
                    {
                        Session = new Session
                        {
                            SessionTypeID = (int)_context.SessionTypes.FirstOrDefault(st => st.Name == "Semi-Private")?.ID,
                            SessionStatus = SessionStatus.Completed,
                            SessionDate = DateTime.Today
                        },
                        SessionSOAP = new SessionSOAP(),
                        SessionExercises = new List<SessionExercise> { new SessionExercise() }
                    },
                new SessionExerciseVM
                    {
                        Session = new Session
                        {
                            SessionTypeID = (int)_context.SessionTypes.FirstOrDefault(st => st.Name == "Semi-Private")?.ID,
                            SessionStatus = SessionStatus.Completed,
                            SessionDate = DateTime.Today
                        },
                        SessionSOAP = new SessionSOAP(),
                        SessionExercises = new List<SessionExercise> { new SessionExercise() }
                    }
                }
            };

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

        //POST: Session/CreateSemiPrivate
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> CreateSemiPrivate(SemiPrivateVM vm)
        {
            try
            {
                // Ensure Sessions list exists
                if (vm.Sessions == null || vm.Sessions.Count != 2)
                {
                    ModelState.AddModelError("", "Both sessions must be provided.");
                }

                if (!ModelState.IsValid)
                {
                    // Repopulate dropdowns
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

                foreach (var sessionVM in vm.Sessions)
                {
                    _context.Sessions.Add(sessionVM.Session);
                    await _context.SaveChangesAsync();

                    sessionVM.SessionSOAP.SessionID = sessionVM.Session.ID;
                    _context.SessionSOAPs.Add(sessionVM.SessionSOAP);
                    await _context.SaveChangesAsync();

                    foreach (var ex in sessionVM.SessionExercises)
                    {
                        ex.SessionID = sessionVM.Session.ID;
                        _context.SessionExercises.Add(ex);
                    }

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }
        }


        // GET: Session/Edit/5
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

            var exercises = session.SessionExercises.ToList();

            exercises.Add(new SessionExercise());

            var vm = new SessionExerciseVM
            {
                SessionStatus = SessionStatus.Completed,
                Session = session,
                SessionSOAP = session.SessionSOAP
                //SessionExercises = exercises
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

        // POST: Session/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, SessionExerciseVM vm)
        {
            if (id != vm.Session.ID)
                return NotFound();

            if (!ModelState.IsValid)
                return View(vm);

            //vm.SessionExercises = vm.SessionExercises?
            //    .Where(e =>
            //        !string.IsNullOrWhiteSpace(e.Exercise) ||
            //        !string.IsNullOrWhiteSpace(e.Spring) ||
            //        !string.IsNullOrWhiteSpace(e.Comments) ||
            //        e.ApparatusID != null ||
            //        e.PropID != null
            //    ).ToList();


            var existingExercises = await _context.SessionExercises
                .Where(e => e.SessionID == vm.Session.ID)
                .AsNoTracking()
                .ToListAsync();

            _context.Entry(vm.Session).State = EntityState.Modified;

            vm.SessionSOAP.SessionID = vm.Session.ID;
            _context.Entry(vm.SessionSOAP).State = EntityState.Modified;

            foreach (var ex in existingExercises)
            {
                if (!vm.SessionExercises.Any(e => e.ID == ex.ID))
                    _context.SessionExercises.Remove(ex);
            }

            // 5. Add or update exercises
            foreach (var ex in vm.SessionExercises)
            {
                ex.SessionID = vm.Session.ID;

                _context.Entry(ex).State = ex.ID == 0
                    ? EntityState.Added
                    : EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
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

            TempData["SuccessMessage"] = "Session archived successfully.";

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

            TempData["SuccessMessage"] = "Session cancelled successfully.";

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

            TempData["ToastMessage"] = "Semi-private session cancelled successfully!";

            if (!string.IsNullOrEmpty(returnURL))
            {
                return Redirect(returnURL);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Session/Delete/5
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

        // POST: Session/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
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
                            table.Cell().BorderBottom(1).Padding(5).Text("IsCancelled");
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

        //Download to Excel file
        public IActionResult DownloadSessions()
        {
            var sessions = _context.Sessions
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .Include(s => s.Client)
                .Include(s => s.SessionSOAP)
                .OrderByDescending(s => s.SessionDate)
                .Select(s => new
                {
                    Date = s.SessionDate.ToString("yyyy-MM-dd"),
                    Status = s.SessionStatus,
                    Client = s.Client.SummaryName,
                    Staff = s.Staff.FormalName,
                    Goals = s.SessionSOAP.Goals,
                    Medical_History = s.SessionSOAP.HealthHistory,
                    Objective_Findings = s.SessionSOAP.ObjectiveFindings,
                    Subjective_Findings = s.SessionSOAP.SubjectiveReports,
                    Plan = s.SessionSOAP.Plan,
                    Comments = s.SessionSOAP.GeneralComments
                })
                .ToList();

            int numRows = sessions.Count;

            if (numRows == 0)
                return NotFound("No data.");

            using (ExcelPackage excel = new ExcelPackage())
            {
                var ws = excel.Workbook.Worksheets.Add("Sessions");

                //Title
                ws.Cells[1, 1].Value = "Movement Unlimited Sessions Report";
                ws.Cells[1, 1, 1, 10].Merge = true;
                ws.Cells[1, 1].Style.Font.Size = 30;
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[1, 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                ws.Cells[1, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[1, 1].Style.Fill.BackgroundColor.SetColor(
                    System.Drawing.ColorTranslator.FromHtml("#624b78"));

                //Timestamp
                DateTime localDate = TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.UtcNow,
                    TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));

                ws.Cells[2, 1, 2, 10].Merge = true;
                ws.Cells[2, 1].Value = $"Created: {localDate}";
                ws.Cells[2, 1].Style.Font.Size = 15;
                ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[2, 1].Style.Font.Italic = true;
                ws.Cells[2, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[2, 1].Style.Fill.BackgroundColor.SetColor(
                    System.Drawing.ColorTranslator.FromHtml("#a2d45e"));

                //Column Title
                ws.Cells[3, 1].LoadFromCollection(sessions, true);

                //Column title style
                using (var headers = ws.Cells[3, 1, 3, 10])
                {
                    headers.Style.Font.Bold = true;
                    ws.Cells[2, 1].Style.Font.Size = 15;
                    headers.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    headers.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    headers.Style.Fill.BackgroundColor.SetColor(
                        System.Drawing.ColorTranslator.FromHtml("#624b78"));
                    headers.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                for (int i = 5; i <= numRows + 3; i++)
                {
                    ws.Cells[i, 1].Style.Numberformat.Format = "yyyy-mm-dd";
                }

                //Column width
                ws.Column(1).Width = 25;

                //row
                for (int i = 5; i <= numRows + 3; i++)
                {
                    var row = ws.Cells[i, 1, i, 10];

                    if (i % 2 == 0)
                    {
                        row.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        row.Style.Fill.BackgroundColor.SetColor(
                            System.Drawing.ColorTranslator.FromHtml("#f4f4f4"));
                    }

                    row.Style.WrapText = true;
                    row.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                }

                //Border
                using (var table = ws.Cells[1, 1, numRows + 3, 10])
                {
                    table.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    table.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    table.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    table.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                //Highlight the date and status column
                int startRow = 4;
                int endRow = numRows + 3;
                for (int i = startRow; i <= endRow; i++)
                {
                    var dateCell = ws.Cells[i, 1];

                    dateCell.Style.Numberformat.Format = "yyyy-mm-dd";

                    dateCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    dateCell.Style.Fill.BackgroundColor.SetColor(
                        System.Drawing.ColorTranslator.FromHtml("#a2d45e"));

                    dateCell.Style.Font.Bold = true;

                    var statusCell = ws.Cells[i, 2];
                    string status = statusCell.Value?.ToString();

                    if (status == "Completed")
                    {
                        statusCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        statusCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);
                    }
                    else if (status == "Cancelled")
                    {
                        statusCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        statusCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightCoral);
                    }
                    else if (status == "Incomplete")
                    {
                        statusCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        statusCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }
                    else if (status == "Archived")
                    {
                        statusCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        statusCell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Khaki);
                    }
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                ws.Column(1).Width = 15; //Date
                ws.Column(2).Width = 15; //Status
                ws.Column(3).Width = 18; //Client
                ws.Column(4).Width = 18; //Staff
                ws.Column(5).Width = 30; //Goals
                ws.Column(6).Width = 30; //Medical history
                ws.Column(7).Width = 30; //Obj. Findings
                ws.Column(8).Width = 30; //Subj. Findings
                ws.Column(9).Width = 30; //Plan
                ws.Column(10).Width = 45; //Comments
                try
                {
                    byte[] data = excel.GetAsByteArray();
                    return File(
                        data,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Movement_Unlimited_Sessions_Report.xlsx"
                    );
                }
                catch
                {
                    return BadRequest("Could not build and download the file.");
                }
            }
        }

    }
}
