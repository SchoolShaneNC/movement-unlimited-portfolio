using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class StaffCreateVM
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public int DepartmentID { get; set; }


        [Required]
        public DateOnly DOB { get; set; }

        [Required]
        [RegularExpression(@"^\d{4,6}$", ErrorMessage = "PIN must be 4-6 digits")]
        public string PIN { get; set; }

        [Compare("PIN", ErrorMessage = "PINs do not match")]
        public string ConfirmPIN { get; set; }
    }
}
