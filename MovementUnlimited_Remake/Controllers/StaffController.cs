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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MovementUnlimited_Remake.Controllers
{
    public class StaffController : ElephantController
    {
        private readonly MovementUnlimitedContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public StaffController(MovementUnlimitedContext context,
                               UserManager<IdentityUser> userManager,
                               RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        private string GetRoleFromDepartment(int departmentId)
        {
            var dept = _context.Departments.Find(departmentId);
            if (dept == null) return "Staff";

            return dept.Name switch
            {
                "Teacher" => "Supervisor",
                "Physiotherapist" => "Supervisor",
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
                        employees = employees.Where(c => c.FirstName.ToLower().StartsWith(term) || c.LastName.ToLower().StartsWith(term));
                    else
                        employees = employees.Where(c => c.FirstName.ToLower().Contains(term) || c.LastName.ToLower().Contains(term));
                }
                else
                {
                    string firstPart = parts[0].Trim().ToLower();
                    string lastPart = parts[1].Trim().ToLower();
                    employees = employees.Where(c =>
                        (firstPart.Length == 1 ? c.FirstName.ToLower().StartsWith(firstPart) : c.FirstName.ToLower().Contains(firstPart)) &&
                        (lastPart.Length == 1 ? c.LastName.ToLower().StartsWith(lastPart) : c.LastName.ToLower().Contains(lastPart))
                    );
                }
                numberFilters++;
            }

            ViewData["SearchFullName"] = SearchFullName;
            ViewData["SearchDepartment"] = SearchFullName;

            if (numberFilters != 0)
            {
                ViewData["Filtering"] = " btn-danger";
                ViewData["numberFilters"] = $"({numberFilters} Filter{(numberFilters > 1 ? "s" : "")} Applied)";
                @ViewData["ShowFilter"] = " show";
            }

            if (!string.IsNullOrEmpty(actionButton))
            {
                page = 1;
                if (sortOptions.Contains(actionButton))
                {
                    if (actionButton == sortField)
                        sortDirection = sortDirection == "asc" ? "desc" : "asc";

                    sortField = actionButton;
                }
            }

            // Sorting logic
            employees = sortField switch
            {
                "FormalName" => sortDirection == "asc"
                    ? employees.OrderBy(w => w.FirstName).ThenBy(w => w.LastName)
                    : employees.OrderByDescending(w => w.FirstName).ThenByDescending(w => w.LastName),
                "Department" => sortDirection == "asc"
                    ? employees.OrderBy(w => w.Department.Name)
                    : employees.OrderByDescending(w => w.Department.Name),
                "SessionTotal" => sortDirection == "asc"
                    ? employees.OrderBy(w => w.Sessions.Count).ThenBy(w => w.FirstName).ThenBy(w => w.LastName)
                    : employees.OrderByDescending(w => w.Sessions.Count).ThenBy(w => w.FirstName).ThenBy(w => w.LastName),
                _ => employees
            };

            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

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

            var staff = new Staff
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                DepartmentID = vm.DepartmentID,
            };
            _context.Add(staff);
            await _context.SaveChangesAsync();

            // Create Identity user
            var user = new IdentityUser
            {
                UserName = staff.ID.ToString()
            };

            var result = await _userManager.CreateAsync(user, vm.PIN);
            if (!result.Succeeded)
            {
                _context.Staffs.Remove(staff);
                await _context.SaveChangesAsync();
                ModelState.AddModelError("", string.Join(", ", result.Errors.Select(e => e.Description)));
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }

            // Assign proper role
            var role = GetRoleFromDepartment(vm.DepartmentID);
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            await _userManager.AddToRoleAsync(user, role);

            // Link Identity user to Staff
            staff.IdentityUserId = user.Id;
            _context.Update(staff);
            await _context.SaveChangesAsync();

            TempData["ToastMessage"] = "&#10003; Staff created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Staff/Edit/5
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null) return NotFound();

            var vm = new StaffEditVM
            {
                ID = staff.ID,
                FirstName = staff.FirstName,
                LastName = staff.LastName,
                DepartmentID = staff.DepartmentID,
                NewPin = null // leave blank
            };

            ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", staff.DepartmentID);
            return View(vm);
        }

        // POST: Staff/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, StaffEditVM vm)
        {
            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", staff.DepartmentID);
                return View(vm);
            }

            // Update staff info
            staff.FirstName = vm.FirstName;
            staff.LastName = vm.LastName;
            staff.DepartmentID = vm.DepartmentID;

            _context.Update(staff);
            await _context.SaveChangesAsync();

            // Reset PIN if provided
            if (!string.IsNullOrWhiteSpace(vm.NewPin))
            {
                await EnsureIdentityUserForStaff(staff); // ensures Identity user exists

                var user = await _userManager.FindByIdAsync(staff.IdentityUserId);
                if (user != null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result = await _userManager.ResetPasswordAsync(user, token, vm.NewPin);

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        ModelState.AddModelError("", $"Failed to reset PIN: {errors}");
                        return View(vm);
                    }
                }
            }

            TempData["ToastMessage"] = "&#10003; Staff updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        private async Task EnsureIdentityUserForStaff(Staff staff)
        {
            if (string.IsNullOrEmpty(staff.IdentityUserId) ||
                await _userManager.FindByIdAsync(staff.IdentityUserId) == null)
            {
                // Create a new Identity user
                var user = new IdentityUser
                {
                    UserName = staff.ID.ToString()
                };

                // Default temporary PIN (can reset later)
                var result = await _userManager.CreateAsync(user, "1234");
                if (!result.Succeeded)
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

                // Assign role based on department
                var role = GetRoleFromDepartment(staff.DepartmentID);
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));

                await _userManager.AddToRoleAsync(user, role);

                // Link Identity user to staff
                staff.IdentityUserId = user.Id;
                _context.Update(staff);
                await _context.SaveChangesAsync();
            }
        }
        // GET: Staff/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var staff = await _context.Staffs
                .Include(s => s.Department)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (staff == null) return NotFound();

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
            return new SelectList(_context.Departments.OrderBy(d => d.Name), "ID", "Name", selectedId);
        }

        private void PopulateDropDownLists(Staff? staff = null)
        {
            ViewData["DepartmentID"] = DepartmentList(staff?.DepartmentID);
        }

        private bool StaffExists(int id) => _context.Staffs.Any(e => e.ID == id);
    }
}