using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovementUnlimited_Remake.Data;
using MovementUnlimited_Remake.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    public class HelpController : Controller
    {
        private readonly MovementUnlimitedContext _context;

        public HelpController(MovementUnlimitedContext context)
        {
            _context = context;
        }

        // GET: Help
        public async Task<IActionResult> Index()
        {
            return View(await _context.Helps.ToListAsync());
        }

        // GET: Help/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var help = await _context.Helps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (help == null)
            {
                return NotFound();
            }

            return View(help);
        }

        // GET: Help/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Help/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Category")] Help help)
        {
            if (ModelState.IsValid)
            {
                _context.Add(help);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(help);
        }

        // GET: Help/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var help = await _context.Helps.FindAsync(id);
            if (help == null)
            {
                return NotFound();
            }
            return View(help);
        }

        // POST: Help/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Category")] Help help)
        {
            if (id != help.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(help);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HelpExists(help.Id))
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
            return View(help);
        }

        // GET: Help/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var help = await _context.Helps
                .FirstOrDefaultAsync(m => m.Id == id);
            if (help == null)
            {
                return NotFound();
            }

            return View(help);
        }

        // POST: Help/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var help = await _context.Helps.FindAsync(id);
            if (help != null)
            {
                _context.Helps.Remove(help);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HelpExists(int id)
        {
            return _context.Helps.Any(e => e.Id == id);
        }
    }
}
