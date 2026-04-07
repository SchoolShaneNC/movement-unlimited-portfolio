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
        public string? NewPin { get; set; }
    }
}