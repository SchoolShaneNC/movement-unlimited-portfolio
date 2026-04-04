using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public LoginModel(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } // this is the PIN
        }

        public void OnGet()
        {
            // nothing needed here
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(Input.Password))
            {
                ModelState.AddModelError("", "PIN is required");
                return Page();
            }

            // Look through all users
            var users = _userManager.Users.ToList();
            IdentityUser matchedUser = null;

            foreach (var user in users)
            {
                var result = await _signInManager.CheckPasswordSignInAsync(user, Input.Password, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    matchedUser = user;
                    break;
                }
            }

            if (matchedUser != null)
            {
                await _signInManager.SignInAsync(matchedUser, isPersistent: false);

                // Optional: redirect based on role
                var roles = await _userManager.GetRolesAsync(matchedUser);
                if (roles.Contains("Admin")) return RedirectToPage("/Admin/Dashboard");
                else return RedirectToPage("/Staff/Dashboard");
            }

            ModelState.AddModelError("", "Invalid PIN");
            return Page();
        }
    }
}