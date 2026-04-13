using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class Staff : Auditable
    {
        [Display(Name = "Teacher Name")]
        public string FormalName
        {
            get { return FirstName + " " + LastName; }
        }
        public int ID { get; set; }

        public string? IdentityUserId { get; set; }

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot be more than 100 characters long.")]
        public string FirstName { get; set; } = "";

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(100, ErrorMessage = "Last name cannot be more than 100 characters long.")]
        public string LastName { get; set; } = "";

        [Required]
        [RegularExpression(@"^\d{4}$|^\d{6}$", ErrorMessage = "PIN must be exactly 4 or 6 digits.")]
        [DataType(DataType.Password)]
        public string PIN { get; set; } = "";

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentID { get; set; }
        public Department? Department { get; set; }
        public ICollection<Client> Clients { get; set; } = new HashSet<Client>();
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();

    }


}
