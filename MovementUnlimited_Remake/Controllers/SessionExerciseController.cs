using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    public class SessionExerciseController : Controller
    {
        private readonly MovementUnlimitedContext _context;

        public SessionExerciseController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: SessionExercise
        public async Task<IActionResult> Index(Session session)
        {
            
            var movementUnlimitedContext = _context.SessionExercises.
                Include(s => s.Session);
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "NameWithDOB");
            ViewData["SessionSOAPID"] = new SelectList(_context.SessionSOAPs, "ID");
            ViewData["SessionTypeID"] = new SelectList(_context.SessionTypes, "ID", "Name");
            ViewData["StaffID"] = new SelectList(_context.Staffs, "ID", "FormalName");
            return View(await movementUnlimitedContext.ToListAsync());
        }

        // GET: SessionExercise/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sessionExercise = await _context.SessionExercises
                .Include(s => s.Session)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (sessionExercise == null)
            {
                return NotFound();
            }

            return View(sessionExercise);
        }


        // GET: SessionExercise/CreateExercise
        public IActionResult Create()
        {

            ViewData["SessionID"] = new SelectList(_context.Sessions, "ID", "ID");
            return View();
        }

        // POST: SessionExercise/CreateExercise
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Apparatus,Prop,Spring,Exercise,Comments,SessionID")] SessionExercise sessionExercise, Session session)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(sessionExercise);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.GetBaseException().Message);
                throw;
            }
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "FirstName", session.ClientID);

            return View(sessionExercise);
        }

        // GET: SessionExercise/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sessionExercise = await _context.SessionExercises.FindAsync(id);
            if (sessionExercise == null)
            {
                return NotFound();
            }
            ViewData["SessionID"] = new SelectList(_context.Sessions, "ID", "ID", sessionExercise.SessionID);
            return View(sessionExercise);
        }

        // POST: SessionExercise/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Apparatus,Prop,Spring,Exercise,Comments,SessionID")] SessionExercise sessionExercise)
        {
            if (id != sessionExercise.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sessionExercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExerciseExists(sessionExercise.ID))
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
            ViewData["SessionID"] = new SelectList(_context.Sessions, "ID", "ID", sessionExercise.SessionID);
            return View(sessionExercise);
        }

        // GET: SessionExercise/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sessionExercise = await _context.SessionExercises
                .Include(s => s.Session)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (sessionExercise == null)
            {
                return NotFound();
            }

            return View(sessionExercise);
        }

        // POST: SessionExercise/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sessionExercise = await _context.SessionExercises.FindAsync(id);
            if (sessionExercise != null)
            {
                _context.SessionExercises.Remove(sessionExercise);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SessionExerciseExists(int id)
        {
            return _context.SessionExercises.Any(e => e.ID == id);
        }
    }
}
