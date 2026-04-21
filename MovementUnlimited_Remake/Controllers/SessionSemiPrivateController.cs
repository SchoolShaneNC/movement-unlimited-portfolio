using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using MovementUnlimited_Remake.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    [Authorize]
    public class SessionSemiPrivateController : Controller
    {
        private readonly MovementUnlimitedContext _context;

        public SessionSemiPrivateController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: SessionSemiPrivate
        public async Task<IActionResult> Index()
        {
            var groups = await _context.Sessions
                .Where(s => s.GroupID != null)
                .Include(s => s.Client)
                .Include(s => s.Staff)
                .Include(s => s.SessionType)
                .GroupBy(s => s.GroupID)
                .ToListAsync();

            var vmList = new List<SemiPrivateVM>();

            foreach (var group in groups)
            {
                vmList.Add(new SemiPrivateVM
                {
                    Sessions = group.Select(s => new SessionExerciseVM
                    {
                        Session = s,
                        SessionSOAP = s.SessionSOAP,
                        SessionExercises = s.SessionExercises.ToList()
                    }).ToList()
                });
            }

            return View(vmList);
        }


        // GET: SessionSemiPrivate/Details/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // GET: SessionSemiPrivate/Create
        [Authorize(Roles = "Admin, Supervisor")]
        public IActionResult Create(string? returnURL = null)
        {
            ViewData["returnURL"] = returnURL ?? Request.Headers["Referer"].ToString();

            var vm = new SemiPrivateVM
            {
                Sessions = new List<SessionExerciseVM>
                {
                    new SessionExerciseVM
                    {
                        Session = new Session{
                            SessionTypeID = (int)_context.SessionTypes.FirstOrDefault(st => st.Name == "Semi-Private")?.ID,
                            SessionStatus = SessionStatus.Incomplete,
                            SessionDate = DateTime.Today
                        },
                        SessionSOAP = new SessionSOAP(),
                        SessionExercises = new List<SessionExercise>()
                    },
                    new SessionExerciseVM
                    {
                        Session = new Session{
                            SessionTypeID = (int)_context.SessionTypes.FirstOrDefault(st => st.Name == "Semi-Private")?.ID,
                            SessionStatus = SessionStatus.Incomplete,
                            SessionDate = DateTime.Today
                        },
                        SessionSOAP = new SessionSOAP(),
                        SessionExercises = new List<SessionExercise>()
                    }
                }
            };

            LoadDropdowns();
            return View(vm);
        }

        // POST: SessionSemiPrivate/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Create(SemiPrivateVM vm)
        {
            try
            {
                // Remove SOAP and exercises completely for admin-only create
                foreach (var s in vm.Sessions)
                {
                    s.SessionSOAP = null;
                    s.SessionExercises = new List<SessionExercise>();
                }

                // Clear validation for SOAP + exercises
                foreach (var key in ModelState.Keys
                    .Where(k => k.Contains("SessionSOAP") || k.Contains("SessionExercises"))
                    .ToList())
                {
                    ModelState[key].Errors.Clear();
                    ModelState[key].ValidationState = ModelValidationState.Valid;
                }

                if (!ModelState.IsValid)
                {
                    LoadDropdowns();
                    return View(vm);
                }

                // SAVE FIRST SESSION
                var s1 = vm.Sessions[0];

                _context.Sessions.Add(s1.Session);
                await _context.SaveChangesAsync();

                int groupId = s1.Session.ID;
                s1.Session.GroupID = groupId;
                _context.Update(s1.Session);

                var soap1 = new SessionSOAP
                {
                    SessionID = s1.Session.ID
                };
                _context.SessionSOAPs.Add(soap1);

                await _context.SaveChangesAsync();

                // SAVE SECOND SESSION
                var s2 = vm.Sessions[1];

                s2.Session.GroupID = groupId;
                _context.Sessions.Add(s2.Session);
                await _context.SaveChangesAsync();

                // Create EMPTY SOAP (admin-only)
                var soap2 = new SessionSOAP
                {
                    SessionID = s2.Session.ID
                };
                _context.SessionSOAPs.Add(soap2);

                await _context.SaveChangesAsync();
                TempData["ToastMessage"] = "&#10003; Semi-Private Session created successfully!";
                return RedirectToAction("Index", "Session");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }

        }



        // GET: SessionSemiPrivate/Edit/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, string? returnURL = null)
        {
            ViewData["returnURL"] = returnURL ?? Request.Headers["Referer"].ToString();

            var sessions = await _context.Sessions
                .Where(s => s.GroupID == id)
                .Include(s => s.Client)
                .Include(s => s.Staff)
                .Include(s => s.SessionSOAP)
                .Include(s => s.SessionExercises)
                .Include(s => s.SessionType)
                .AsNoTracking()
                .ToListAsync();

            if (!sessions.Any())
                return NotFound();

            var vm = new SemiPrivateVM
            {
                Sessions = sessions.Select(s => new SessionExerciseVM
                {
                    SessionStatus = s.SessionStatus = SessionStatus.Completed,
                    Session = s,
                    SessionSOAP = s.SessionSOAP ?? new SessionSOAP(),
                    SessionExercises = s.SessionExercises.ToList()
                }).ToList()
            };

            LoadDropdowns();
            return View(vm);
        }


        // POST: SessionSemiPrivate/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, SemiPrivateVM vm)
        {
            // Clean SOAP + Exercises before validation
            foreach (var s in vm.Sessions)
            {
                // Remove SOAP if empty
                if (s.SessionSOAP != null && s.SessionSOAP.IsEmpty)
                    s.SessionSOAP = null;

                // Remove empty exercises
                s.SessionExercises = s.SessionExercises
                    .Where(e => !e.IsEmpty)
                    .ToList();
            }


            TryValidateModel(vm);

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(vm);
            }

            foreach (var s in vm.Sessions)
            {
                // UPDATE SESSION
                _context.Update(s.Session);

                // UPDATE SOAP
                if (s.SessionSOAP != null)
                {
                    if (s.SessionSOAP.ID == 0)
                    {
                        // NEW SOAP
                        s.SessionSOAP.SessionID = s.Session.ID;
                        _context.SessionSOAPs.Add(s.SessionSOAP);
                    }
                    else
                    {
                        // EXISTING SOAP — RELOAD FROM DATABASE
                        var existingSOAP = await _context.SessionSOAPs
                            .FirstOrDefaultAsync(x => x.ID == s.SessionSOAP.ID);

                        if (existingSOAP != null)
                        {
                            // Update fields manually
                            existingSOAP.Goals = s.SessionSOAP.Goals;
                            existingSOAP.HealthHistory = s.SessionSOAP.HealthHistory;
                            existingSOAP.SubjectiveReports = s.SessionSOAP.SubjectiveReports;
                            existingSOAP.GeneralComments = s.SessionSOAP.GeneralComments;
                            existingSOAP.ObjectiveFindings = s.SessionSOAP.ObjectiveFindings;
                            existingSOAP.Plan = s.SessionSOAP.Plan;

                            _context.Entry(existingSOAP).State = EntityState.Modified;
                        }
                    }

                }

                // UPDATE EXERCISES
                foreach (var ex in s.SessionExercises)
                {
                    if (ex.ID == 0)
                    {
                        ex.SessionID = s.Session.ID;
                        _context.SessionExercises.Add(ex);
                    }
                    else
                    {
                        var existingEx = await _context.SessionExercises
                            .FirstOrDefaultAsync(x => x.ID == ex.ID);

                        if (existingEx != null)
                        {
                            existingEx.ApparatusID = ex.ApparatusID;
                            existingEx.PropID = ex.PropID;
                            existingEx.Exercise = ex.Exercise;
                            existingEx.Spring = ex.Spring;
                            existingEx.Comments = ex.Comments;

                            _context.Entry(existingEx).State = EntityState.Modified;
                        }
                    }

                }
            }

            await _context.SaveChangesAsync();
            TempData["ToastMessage"] = "&#10003; Semi-Private Session updated successfully!";
            return RedirectToAction("Index", "Session");
        }


        // GET: SessionSemiPrivate/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await _context.Sessions
                .Include(s => s.Client)
                .Include(s => s.SessionType)
                .Include(s => s.Staff)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST: SessionSemiPrivate/Delete/5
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

            TempData["ToastMessage"] = "&#10003; Session deleted successfully!";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SessionExists(int id)
        {
            return _context.Sessions.Any(e => e.ID == id);
        }

        private void LoadDropdowns()
        {
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["SessionStatus"] = new SelectList(Enum.GetValues(typeof(SessionStatus)));
            ViewData["ApparatusID"] = new SelectList(_context.Apparatuses, "ID", "Name");
            ViewData["PropID"] = new SelectList(_context.Props, "ID", "Name");
            ViewData["StrapHandle"] = new SelectList(Enum.GetValues(typeof(StrapHandle)));
        }
    }
}
