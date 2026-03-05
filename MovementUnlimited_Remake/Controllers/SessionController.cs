using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.Utilities;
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
        public async Task<IActionResult> Index(string? SearchString, DateTime? startDate, DateTime? endDate,int? ClientID,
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

        // GET: Session/Create
        public IActionResult Create()
        {
            Session session = new Session
            {
                SessionDate = DateTime.Today,
                SessionSOAP = new SessionSOAP()
            };

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, session.SessionSOAPID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName", session.StaffID);
            return View(session);
        }

        // POST: Session/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,SessionDate,SessionStatus,SessionTypeID,AdminNote,AdminInitial,IsPaid,IsCancelled,SessionPerWeek,HasNextAppointment,HasCommProgress,IsReferredExternally,ReferredBy,IsReadyToProgress,IsCourseCorrectionNeed,IsTeamConsult,OngoingAmountUsed,InsuranceCompany,CoverageAmountPerYear,PhysioTherapist,CoverageResets,CoverageShared,CommWithPhysio,SessionSOAPID,Goals,HealthHistory,GeneralComments,SubjectiveReports,ObjectiveFindings,Plan,GearBar,StopperSetting,HeadRest,StrapHandle,HasTowel,HasPosturePillow,HasHeadPad,HasRubberPads,ClientID,StaffID")] Session session, SessionSOAP sessionSOAP)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    session.SessionSOAP = sessionSOAP;
                    _context.Add(session);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Goals");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "HealthHistory");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "SubjectiveReports");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "ObjectiveFindings");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "Plan");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName", session.StaffID);
            return View(session);
        }

        // GET: Session/Edit/5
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
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName", session.StaffID);
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
            return View(session);
        }

        // POST: Session/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,SessionDate,SessionStatus,SessionTypeID,AdminNote,AdminInitial,IsPaid,IsCancelled,SessionPerWeek,HasNextAppointment,HasCommProgress,IsReferredExternally,ReferredBy,IsReadyToProgress,IsCourseCorrectionNeed,IsTeamConsult,OngoingAmountUsed,InsuranceCompany,CoverageAmountPerYear,PhysioTherapist,CoverageResets,CoverageShared,CommWithPhysio,SessionSOAPID,GearBar,StopperSetting,HeadRest,StrapHandle,HasTowel,HasPosturePillow,HasHeadPad,HasRubberPads,ClientID,StaffID")] Session session)
        {
            if (id != session.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(session);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExists(session.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments", session.SessionSOAPID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName", session.StaffID);
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
            return View(session);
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
