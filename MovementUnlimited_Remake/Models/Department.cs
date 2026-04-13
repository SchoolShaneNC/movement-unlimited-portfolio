using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class Department : Auditable
    {
        public int ID { get; set; }

        [Display(Name = "Department")]
        [Required(ErrorMessage = "You cannot leave the department name blank.")]
        [StringLength(100, ErrorMessage = "Department name cannot be more than 100 characters long.")]
        public string Name { get; set; } = "";
        public ICollection<Staff> Staffs { get; set; } = new HashSet<Staff>();
    }
}
