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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;



namespace MovementUnlimited_Remake.Controllers
{
    public class StaffController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public StaffController(MovementUnlimitedContext context,
                               UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        private string GetRoleFromDepartment(int departmentId)
        {
            var dept = _context.Departments.Find(departmentId);
            if (dept == null) return "Staff"; // fallback role

            return dept.Name switch
            {
                "Teaching" => "Teacher",
                "Physiotherapy" => "Physiotherapist",
                "Admin" => "Admin",
                _ => "Staff"
            };
        }

        // GET: Staff
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Index(int? page, int? pageSizeID, int? DepartmentID,
            string actionButton, string SearchFullName, string sortDirection = "desc", string sortField = "FirstName")
        {
            string[] sortOptions = new[] { "FormalName", "Department", "SessionTotal" };


            var employees = _context.Staffs
                .Include(s => s.Department)
                .Include(s => s.Sessions)
                .AsNoTracking();



            PopulateDropDownLists();

            ViewData["Filtering"] = "btn-outline-secondary";
            int numberFilters = 0;

            if (DepartmentID.HasValue)
            {
                employees = employees.Where(e => e.DepartmentID == DepartmentID);
                numberFilters++;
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
                        employees = employees.Where(c =>
                            c.FirstName.ToLower().StartsWith(term) ||
                            c.LastName.ToLower().StartsWith(term)
                        );
                    }
                    else
                    {
                        //Full name search
                        employees = employees.Where(c =>
                            c.FirstName.ToLower().Contains(term) ||
                            c.LastName.ToLower().Contains(term)
                        );
                    }
                }
                else if (parts.Length >= 2)
                {
                    string firstPart = parts[0].Trim().ToLower();
                    string lastPart = parts[1].Trim().ToLower();

                    employees = employees.Where(c =>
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
            ViewData["SearchFullName"] = SearchFullName;
            ViewData["SearchDepartment"] = SearchFullName;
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
            if (sortField == "FormalName")
            {
                if (sortDirection == "asc")
                {
                    employees = employees
                        .OrderBy(w => w.FirstName)
                        .ThenBy(w => w.LastName);
                }
                else
                {
                    employees = employees
                        .OrderByDescending(w => w.FirstName)
                        .ThenByDescending(w => w.LastName);
                }
            }
            if (sortField == "Department")
            {
                if (sortDirection == "asc")
                {
                    employees = employees
                        .OrderBy(w => w.Department.Name);
                }
                else
                {
                    employees = employees
                        .OrderByDescending(w => w.Department.Name);
                }
            }
            if (sortField == "SessionTotal")
            {
                if (sortDirection == "asc")
                {
                    employees = employees
                        .OrderBy(w => w.Sessions.Count)
                        .ThenBy(w => w.FirstName)
                        .ThenBy(w => w.LastName);
                }
                else
                {
                    employees = employees
                        .OrderByDescending(w => w.Sessions.Count)
                          .ThenBy(w => w.FirstName)
                        .ThenBy(w => w.LastName); ;
                }
            }


            //Set sort for next time
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            //return View(await movementUnlimitedContext.ToListAsync());

            int pageSize = PageSizeHelper.SetPageSize(HttpContext, pageSizeID, ControllerName());
            ViewData["pageSizeID"] = PageSizeHelper.PageSizeList(pageSize);
            var pagedData = await PaginatedList<Staff>.CreateAsync(employees.AsNoTracking(), page ?? 1, pageSize);

            return View(pagedData);
        }


        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Details(int? id, int? page, int? pageSizeID,
        string actionButton, string sortDirection = "desc", string sortField = "SessionDate")
        {
            if (id == null)
            {
                return NotFound();
            }

            string[] sortOptions = new[] { "SessionDate", "FormalName" };


            var staff = await _context.Staffs
                .Include(s => s.Department)
                .Include(s => s.Sessions)
                .ThenInclude(s => s.Client)
                  .Include(s => s.Sessions)
                .ThenInclude(s => s.SessionType)
                .FirstOrDefaultAsync(s => s.ID == id);

            var sessions = _context.Sessions
                .Where(s => s.StaffID == id)
                .Include(s => s.Staff)
                .AsNoTracking();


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
            if (sortField == "FormalName")
            {
                if (sortDirection == "asc")
                {
                    sessions = sessions
                        .OrderBy(w => w.Client.FormalName);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(w => w.Client.FormalName);
                }
            }
            if (sortField == "SessionDate")
            {
                if (sortDirection == "asc")
                {
                    sessions = sessions
                        .OrderBy(w => w.SessionDate)
                        .ThenBy(w => w.Client.FormalName);
                }
                else
                {
                    sessions = sessions
                        .OrderByDescending(w => w.SessionDate)
                        .ThenBy(w => w.Client.FormalName);
                }
            }


            // Pass sort info to view
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;


            if (staff == null)
            {
                return NotFound();
            }

            return View(staff);


        }

        // GET: Staff/Create
        [Authorize(Roles = "Admin, Supervisor")]
        public IActionResult Create()
        {
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name");
            return View();
        }

        // POST: Staff/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(StaffCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }

            // Add Staff entity
            var staff = new Staff
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                DepartmentID = vm.DepartmentID,
                DOB = vm.DOB
            };
            _context.Add(staff);
            await _context.SaveChangesAsync();

            var user = new IdentityUser
            {
                UserName = staff.ID.ToString()
            };

            var result = await _userManager.CreateAsync(user, vm.PIN);
            if (!result.Succeeded)
            {
                _context.Staffs.Remove(staff); // rollback
                await _context.SaveChangesAsync();

                ModelState.AddModelError("", string.Join(", ", result.Errors.Select(e => e.Description)));
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }

            // Assign role based on department
            var role = GetRoleFromDepartment(vm.DepartmentID);
            await _userManager.AddToRoleAsync(user, role);

            TempData["StaffCreated"] = $"Staff {staff.FirstName} {staff.LastName} created successfully!";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPin(int id)
        {
            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null) return NotFound();

            var vm = new ResetPinVM
            {
                StaffID = staff.ID,
                StaffName = $"{staff.FirstName} {staff.LastName}"
            };

            return View(vm);
        }

        // GET: Staff/Edit/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null)
            {
                return NotFound();
            }
            ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", staff.DepartmentID);
            return View(staff);
        }

        // POST: Staff/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, [Bind("ID,FirstName,LastName,DepartmentID")] Staff staff, string? NewPin)
        {
            if (id != staff.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(staff);
                    await _context.SaveChangesAsync();

                    if (!string.IsNullOrEmpty(NewPin))
                    {
                        var user = await _userManager.FindByNameAsync(staff.ID.ToString());

                        if (user != null)
                        {
                            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                            var result = await _userManager.ResetPasswordAsync(user, token, NewPin);

                            if (!result.Succeeded)
                            {
                                ModelState.AddModelError("", "Failed to reset PIN.");
                                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", staff.DepartmentID);
                                return View(staff);
                            }
                        }
                    }

                    TempData["StaffUpdated"] = "Staff updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StaffExists(staff.ID))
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

            ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", staff.DepartmentID);
            return View(staff);
        }

        // GET: Staff/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var staff = await _context.Staffs
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (staff == null)
            {
                return NotFound();
            }

            return View(staff);
        }

        // POST: Staff/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var staff = await _context.Staffs.FindAsync(id);
            if (staff != null)
            {
                _context.Staffs.Remove(staff);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        private SelectList DepartmentList(int? selectedId)
        {
            return new SelectList(_context.Departments
                .OrderBy(d => d.Name), "ID", "Name", selectedId);
        }


        private void PopulateDropDownLists(Staff? staff = null)
        {
            ViewData["DepartmentID"] = DepartmentList(staff?.DepartmentID);
        }



        private bool StaffExists(int id)
        {
            return _context.Staffs.Any(e => e.ID == id);
        }
    }
}
