using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.CustomControllers;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    public class ClientSessionController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;

        public ClientSessionController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: ClientSession
        public async Task<IActionResult> Index(int? clientID, string? actionButton, string sortDirection = "asc", string sortField = "Session")
        {
            var sessions = _context.Sessions
            .Include(s => s.Client)
            .Include(s => s.SessionDate)
            .Include(s => s.SessionType)
            .Include(s => s.Staff)
            .AsNoTracking();
            //List of sort options.
            //NOTE: make sure this array has matching values to the column headings
            string[] sortOptions = new[] { "SessionDate" };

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
                        .OrderBy(p => p.SessionDate.Date);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(p => p.SessionDate.Date);
                }
            }
            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            var client = await _context.Clients.FindAsync(clientID);
            if (client == null)
                return NotFound();

            ViewBag.Client = client;

            var session = await _context.Sessions
                .Include(s => s.Staff)
                .Where(s => s.ClientID == clientID)
                .ToListAsync();

            return View(session);
        }

        // GET: ClientSession/Details/5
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

        // GET: ClientSession/Create
        public async Task<IActionResult> Create(int clientID, int sessionTypeID)
        {
            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.ID == clientID);

            if (client == null)
                return NotFound();

            var sessionType = await _context.SessionTypes
                .FirstOrDefaultAsync(st => st.ID == sessionTypeID);

            if (sessionType == null)
                return NotFound();

            var session = new Session
            {
                ClientID = client.ID,
                SessionTypeID = sessionType.ID
            };

            ViewBag.Client = client;
            ViewBag.Client = sessionType;


            return View(session);


            //ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName");
            //ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            //ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            //ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName");
            //return View();
        }


        // POST: ClientSession/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,SessionDate,SessionStatus,SessionTypeID,AdminNote,AdminInitial,IsPaid,IsCancelled,SessionPerWeek,HasNextAppointment,HasCommProgress,IsReferredExternally,ReferredBy,IsReadyToProgress,IsCourseCorrectionNeed,IsTeamConsult,OngoingAmountUsed,InsuranceCompany,CoverageAmountPerYear,PhysioTherapist,CoverageResets,CoverageShared,CommWithPhysio,SessionSOAPID,GearBar,StopperSetting,HeadRest,StrapHandle,HasTowel,HasPosturePillow,HasHeadPad,HasRubberPads,ClientID,StaffID")] Session session)
        {
            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index), new { clientID = session.ClientID });
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments", session.SessionSOAPID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName", session.StaffID);
            return View(session);
        }

        // GET: ClientSession/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
            {
                return NotFound();
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments", session.SessionSOAPID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName", session.StaffID);
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
            ViewData["CommWithPhysio"] = new SelectList(Enum.GetValues(typeof(CommWithPhysio)));
            return View(session);
        }

        // POST: ClientSession/Edit/5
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
                return RedirectToAction(nameof(Index), new { clientID = session.ClientID });
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments", session.SessionSOAPID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName", session.StaffID);
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
            return View(session);
        }

        // GET: ClientSession/Delete/5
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
    }
}
