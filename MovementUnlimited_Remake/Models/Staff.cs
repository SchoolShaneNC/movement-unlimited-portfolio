using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class Staff
    {
        [Display(Name = "Teacher Name")]
        public string FormalName
        {
            get { return FirstName + " " + LastName; }
        }
        public int ID { get; set; }

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "You cannot leave the last name blank.")]
        [StringLength(50, ErrorMessage = "First name cannot be more than 100 characters long.")]
        public string FirstName { get; set; } = "";

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "You cannot leave the last name blank.")]
        [StringLength(100, ErrorMessage = "Last name cannot be more than 100 characters long.")]
        public string LastName { get; set; } = "";


        [Display(Name = "Department")]
        [Required(ErrorMessage = "You cannot leave the department empty.")]
        public int DepartmentID { get; set; }
        public Department? Department { get; set; }
        public ICollection<Client> Clients { get; set; } = new HashSet<Client>();
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
