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
                 .Include(s => s.Clients)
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
        public async Task<IActionResult> Details(int? id, string sortField = "SessionDate", string sortDirection = "desc")
        {
            if (id == null) return NotFound();

            // Load staff with related data
            var staff = await _context.Staffs
                .Include(s => s.Department)
                .Include(s => s.Clients)
                .Include(s => s.Sessions)
                    .ThenInclude(s => s.Client)
                .Include(s => s.Sessions)
                    .ThenInclude(s => s.SessionType)
                .FirstOrDefaultAsync(s => s.ID == id);

            var totalClients = await _context.Clients
               .Where(c => c.Sessions.Any(s => s.StaffID == staff.ID))
               .CountAsync();


            if (staff == null) return NotFound();

            // Filter only today's sessions AND exclude archived
            var today = DateTime.Today;
            //var todaysSessions = staff.Sessions
            //    .Where(s => s.SessionDate.Date == today && s.SessionStatus != SessionStatus.Archived)
            //    .AsQueryable();
            var todayStart = DateTime.Today;
            var todayEnd = todayStart.AddDays(1);

            var todaysSessions = staff.Sessions
                .Where(s => s.SessionDate >= todayStart
                         && s.SessionDate < todayEnd
                         && s.SessionStatus != SessionStatus.Archived)
                .AsQueryable();

            // Apply sorting
            if (sortField == "FormalName")
                todaysSessions = sortDirection == "asc"
                    ? todaysSessions.OrderBy(s => s.Client.FormalName)
                    : todaysSessions.OrderByDescending(s => s.Client.FormalName);
            else // SessionDate
                todaysSessions = sortDirection == "asc"
                    ? todaysSessions.OrderBy(s => s.SessionDate).ThenBy(s => s.Client.FormalName)
                    : todaysSessions.OrderByDescending(s => s.SessionDate).ThenBy(s => s.Client.FormalName);

            // Build the RecentSessionVM
            var recentSessionVM = new RecentSessionVM
            {
                TotalClients = totalClients,
                TotalSessions = staff.Sessions.Count,
                CompletedSessions = staff.Sessions.Count(s => s.SessionStatus == SessionStatus.Completed),
                IncompleteSessions = staff.Sessions.Count(s => s.SessionStatus == SessionStatus.Incomplete),
                ArchivedSessions = staff.Sessions.Count(s => s.SessionStatus == SessionStatus.Archived),
                SessionsToday = todaysSessions.Count(),
                RecentSessions = todaysSessions.ToList() // filtered sessions
            };

            var viewModel = new StaffStatsVM
            {
                Staff = staff,
                RecentSessionVM = recentSessionVM
            };

            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;

            return View(viewModel);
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
            // basic validation
            if (!ModelState.IsValid)
            {
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }

            // duplicate PIN check
            if (await _context.Staffs.AnyAsync(s => s.PIN == vm.PIN))
            {
                ModelState.AddModelError("PIN", "PIN already exists. Please choose a different one.");
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }

            // Duplicate Name check
            bool nameDuplicateExists = await _context.Staffs
                .AnyAsync(s =>
                    s.FirstName.ToLower() == vm.FirstName.ToLower() &&
                    s.LastName.ToLower() == vm.LastName.ToLower()
                );

            if (nameDuplicateExists)
            {
                TempData["StaffDuplicateWarning"] =
                    $"A staff member named exactly {vm.FirstName} {vm.LastName} already exists.";
            }

            var staff = new Staff
            {
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                DepartmentID = vm.DepartmentID,
                PIN = vm.PIN
            };

            try
            {
                _context.Add(staff);
                await _context.SaveChangesAsync();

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

                var role = GetRoleFromDepartment(vm.DepartmentID);

                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }

                await _userManager.AddToRoleAsync(user, role);

                staff.IdentityUserId = user.Id;
                _context.Update(staff);
                await _context.SaveChangesAsync();

                TempData["StaffCreated"] = "Staff created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("PIN", "PIN already exists.");
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }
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
                NewPin = null
            };

            ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", staff.DepartmentID);
            return View(vm);
        }

        // POST: Staff/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Supervisor")]
        public async Task<IActionResult> Edit(int id, StaffEditVM vm)
        {
            if (id != vm.ID) return NotFound();

            var staff = await _context.Staffs.FindAsync(id);
            if (staff == null) return NotFound();

            // Ensure Identity user exists
            await EnsureIdentityUserForStaff(staff);

            // Check duplicate PIN
            if (!string.IsNullOrEmpty(vm.NewPin))
            {
                bool pinExists = await _context.Staffs
                    .AnyAsync(s => s.PIN == vm.NewPin && s.ID != vm.ID);

                if (pinExists)
                    ModelState.AddModelError("NewPin", "*PIN already exists. Choose another one.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }

            //Update basic fields
            staff.FirstName = vm.FirstName;
            staff.LastName = vm.LastName;
            staff.DepartmentID = vm.DepartmentID;

            // Update PIN if provided
            if (!string.IsNullOrEmpty(vm.NewPin))
            {
                staff.PIN = vm.NewPin;

                var identityUser = await _userManager.FindByIdAsync(staff.IdentityUserId);
                var token = await _userManager.GeneratePasswordResetTokenAsync(identityUser);
                var result = await _userManager.ResetPasswordAsync(identityUser, token, vm.NewPin);

                if (!result.Succeeded)
                {
                    ModelState.AddModelError("NewPin", string.Join(", ", result.Errors.Select(e => e.Description)));
                    ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                    return View(vm);
                }
            }

            // Update Identity role if department changed
            var userRoles = await _userManager.GetRolesAsync(await _userManager.FindByIdAsync(staff.IdentityUserId));
            var newRole = GetRoleFromDepartment(vm.DepartmentID);

            if (!userRoles.Contains(newRole))
            {
                await _userManager.RemoveFromRolesAsync(await _userManager.FindByIdAsync(staff.IdentityUserId), userRoles);

                if (!await _roleManager.RoleExistsAsync(newRole))
                    await _roleManager.CreateAsync(new IdentityRole(newRole));

                await _userManager.AddToRoleAsync(await _userManager.FindByIdAsync(staff.IdentityUserId), newRole);
            }

            try
            {
                _context.Update(staff);
                await _context.SaveChangesAsync();

                TempData["StaffUpdated"] = "Staff updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Error saving staff changes. Possible duplicate PIN.");
                ViewData["DepartmentID"] = new SelectList(_context.Departments, "ID", "Name", vm.DepartmentID);
                return View(vm);
            }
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