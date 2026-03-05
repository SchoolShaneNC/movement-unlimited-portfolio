using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using NuGet.Packaging.Signing;

namespace MovementUnlimited_Remake.Controllers
{
    public class Sessionv2Controller : Controller
    {
        private readonly MovementUnlimitedContext _context;

        public Sessionv2Controller(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: Sessionv2
        public async Task<IActionResult> Index()
        {
            var movementUnlimitedContext = _context.Sessions.Include(s => s.Client).Include(s => s.SessionSOAP).Include(s => s.SessionType).Include(s => s.Staff);
            return View(await movementUnlimitedContext.ToListAsync());
        }

        // GET: Sessionv2/Details/5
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

        // GET: Sessionv2/Create
        public IActionResult Create()
        {
            Session session = new Session
            {
                SessionDate = DateTime.Now,
                SessionSOAP = new SessionSOAP()

            };

            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName");
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));

            return View();
        }

        // POST: Sessionv2/Create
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
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID", "GeneralComments", session.SessionSOAPID);
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name", session.SessionTypeID);
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FirstName", session.StaffID);
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));

            return View(session);
        }

        // GET: Sessionv2/Edit/5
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
            return View(session);
        }

        // POST: Sessionv2/Edit/5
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
            return View(session);
        }

        // GET: Sessionv2/Delete/5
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

        // POST: Sessionv2/Delete/5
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
