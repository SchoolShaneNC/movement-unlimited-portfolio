using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    [Authorize]
    public class ClientController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;
        private readonly UserManager<IdentityUser> _userManager;


        public ClientController(MovementUnlimitedContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Client
        public async Task<IActionResult> Index(int? page, int? pageSizeID, int? ClientID,
            string actionButton, string SearchFullName, DateOnly? filterDOB, string sortDirection = "desc", string sortField = "FirstName")
        {

            string[] sortOptions = new[] { "SummaryName", "DOB" };

            /*            var sessions = _context.Sessions
                                .Include(c=> c.SessionDate)
                                .Include(c => c.Client)
                                .Include(c => c.Staff)
                                .Include(c => c.SessionExercises).ThenInclude(c => c.Apparatus)
                                .Where(c => c.ClientID == ClientID.GetValueOrDefault())
                                .AsNoTracking();
            */
            //Count the number of filters applied - start by assuming no filters
            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;

            var clients = _context.Clients
                 .Include(c => c.Sessions)
                 .ThenInclude(s => s.Staff)
                 .AsNoTracking();

            if (!User.IsInRole("Admin"))
            {
                var currentUser = await _userManager.GetUserAsync(User);

                if (currentUser != null)
                {
                    clients = clients.Where(c =>
                        c.Sessions.Any(s => s.Staff.IdentityUserId == currentUser.Id));
                }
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
                        clients = clients.Where(c =>
                            c.FirstName.ToLower().StartsWith(term) ||
                            c.LastName.ToLower().StartsWith(term)
                        );
                    }
                    else
                    {
                        //Full name search
                        clients = clients.Where(c =>
                            c.FirstName.ToLower().Contains(term) ||
                            c.LastName.ToLower().Contains(term)
                        );
                    }
                }
                else if (parts.Length >= 2)
                {
                    string firstPart = parts[0].Trim().ToLower();
                    string lastPart = parts[1].Trim().ToLower();

                    clients = clients.Where(c =>
                        //First name: full or initial
                        (firstPart.Length == 1
                            ? c.FirstName.ToLower().StartsWith(firstPart)
                            : c.FirstName.ToLower().Contains(firstPart)
                        )
                        &&
                        //Last name: full or initial
                        (lastPart.Length == 1
                            ? c.LastName.ToLower().StartsWith(lastPart)
                            : c.LastName.ToLower().Contains(lastPart)
                        )
                    );
                }

                numberFilters++;
            }
            if (filterDOB.HasValue)
            {
                clients = clients.Where(c => c.DOB == filterDOB.Value);
                numberFilters++;
                /*                var startDate = new DateOnly(filterDOB.Value, 1, 1);
                                var endDate = new DateOnly(filterDOB.Value, 12, 31);

                                clients = clients.Where(c => c.DOB >= startDate && c.DOB <= endDate);
                                numberFilters++;*/
            }
            ViewData["SearchFullName"] = SearchFullName;
            ViewData["filterDOB"] = filterDOB;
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
            if (!String.IsNullOrEmpty(actionButton)) //Form Submitted so lets sort!
            {
                page = 1;//Reset back to first page when sorting or filtering

                if (sortOptions.Contains(actionButton))//Change of sort is requested
                {
                    if (actionButton == sortField) //Reverse order on same field
                    {
                        sortDirection = sortDirection == "asc" ? "desc" : "asc";
                    }
                    sortField = actionButton;//Sort by the button clicked
                }
            }

            //Now we know which field and direction to sort by.
            if (sortField == "SummaryName")
            {
                if (sortDirection == "asc")
                {
                    clients = clients
                        .OrderBy(w => w.FirstName)
                        .ThenBy(w => w.LastName);
                }
                else
                {
                    clients = clients
                        .OrderByDescending(w => w.FirstName)
                        .ThenByDescending(w => w.LastName);
                }
            }
            if (sortField == "DOB")
            {
                if (sortDirection == "asc")
                {
                    clients = clients
                        .OrderBy(p => p.DOB);
                }
                else
                {
                    clients = clients
                        .OrderByDescending(p => p.DOB);
                }
            }

            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;


            //Handle Paging
            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Client>.CreateAsync(clients.AsNoTracking(), page ?? 1, pageSize);

            return View(pagedData);
        }
        // GET: Client/Details/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = await _context.Clients
                .FirstOrDefaultAsync(m => m.ID == id);
            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        // GET: Client/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Client/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("ID,FirstName,LastName,DOB,MedicalHistoryURL")] Client client)
        {
            if (ModelState.IsValid)
            {
                //CHECK FOR DUPLICATE FIRST
                bool duplicateExists = await _context.Clients
                    .AnyAsync(c =>
                        c.FirstName.ToLower() == client.FirstName.ToLower() &&
                        c.LastName.ToLower() == client.LastName.ToLower()
                    );

                if (duplicateExists)
                {
                    TempData["ClientDuplicateWarning"] =
                        $"Warning A client With the exact same name {client.FirstName} {client.LastName} already exists.";
                }

                //THEN SAVE
                _context.Add(client);
                await _context.SaveChangesAsync();

                TempData["ClientCreated"] = true;

                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }

        // GET: Client/Edit/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int? id, SessionExerciseVM vm)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        // POST: Client/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, [Bind("ID,FirstName,LastName,DOB,MedicalHistoryURL")] Client client)
        {
            if (id != client.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(client);
                    await _context.SaveChangesAsync();
                    //TempData["SuccessMessage"] = "Client updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClientExists(client.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["ClientUpdated"] = true;
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }

        // GET: Client/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = await _context.Clients
                .FirstOrDefaultAsync(m => m.ID == id);
            if (client == null)
            {
                return NotFound();
            }

            return View(client);
        }

        // POST: Client/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClientExists(int id)
        {
            return _context.Clients.Any(e => e.ID == id);
        }
    }
}
