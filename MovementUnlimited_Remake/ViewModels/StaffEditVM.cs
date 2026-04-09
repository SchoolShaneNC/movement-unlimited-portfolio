using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class StaffEditVM
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name="Department Name")]
        public int DepartmentID { get; set; }
        [Display(Name="New PIN")]
        [RegularExpression(@"^\d{4}$|^\d{6}$", ErrorMessage = "PIN must be exactly 4 or 6 digits.")]
        [DataType(DataType.Password)]
        public string? NewPin { get; set; }
    }
}