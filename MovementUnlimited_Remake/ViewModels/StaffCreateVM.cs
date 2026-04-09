using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class StaffCreateVM
    {
        [Display(Name = "First Name")]
        [Required]
        public string FirstName { get; set; }


        [Display(Name = "Last Name")]
        [Required]
        public string LastName { get; set; }


        [Display(Name = "Department")]
        [Required]
        public int DepartmentID { get; set; }


        [Display(Name = "Date Of Birth")]
        [Required]
        public DateOnly DOB { get; set; }


        [Display(Name = "PIN")]
        [Required]
        [RegularExpression(@"^\d{4}$|^\d{6}$", ErrorMessage = "PIN must be exactly 4 or 6 digits.")]
        [DataType(DataType.Password)]
        public string PIN { get; set; }


        [Display(Name = "Confirm PIN")]
        [Compare("PIN", ErrorMessage = "PINs do not match")]
        public string ConfirmPIN { get; set; }
    }
}