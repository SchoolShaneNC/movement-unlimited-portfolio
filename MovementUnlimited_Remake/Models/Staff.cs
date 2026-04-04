using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class Staff : IValidatableObject
    {
        [Display(Name = "Teacher Name")]
        public string FormalName
        {
            get { return FirstName + " " + LastName; }
        }
        public int ID { get; set; }

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot be more than 100 characters long.")]
        public string FirstName { get; set; } = "";

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(100, ErrorMessage = "Last name cannot be more than 100 characters long.")]
        public string LastName { get; set; } = "";

<<<<<<< HEAD
        [Required]
        [RegularExpression(@"^\d{4,6}$", ErrorMessage = "PIN must be 4-6 digits")]
        public string PIN { get; set; } = "";
=======
        public string? Age
        {
            get
            {
                if (DOB == null) { return null; }
                DateTime today = DateTime.Today;
                int? a = today.Year - DOB?.Year -
                ((today.Month < DOB?.Month || (today.Month == DOB?.Month && today.Day < DOB?.Day) ? 1 : 0));
                return a.ToString();
            }
        }
        [Display(Name = "Age")]
        public string AgeSummary => (DOB == null) ? "Unknown" : Age;


        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date of Birth is required.")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateOnly? DOB { get; set; }

>>>>>>> 24ef3be359f685b0d6f941a66b39b3c18a7635a2

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentID { get; set; }
        public Department? Department { get; set; }
        public ICollection<Client> Clients { get; set; } = new HashSet<Client>();
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            if (DOB.GetValueOrDefault() > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult("Date of Birth cannot be in the future.", ["DOB"]);
            }
            if (DOB.GetValueOrDefault() < DateOnly.FromDateTime(DateTime.Today.AddYears(-80)) || DOB.GetValueOrDefault() > DateOnly.FromDateTime(DateTime.Today.AddYears(-18)))
            {
                yield return new ValidationResult("Age must be between 18-80 years old.", ["DOB"]);
            }
        }
    }


}
