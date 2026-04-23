using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class Client : Auditable, IValidatableObject
    {
        #region Summary

        [Display(Name = "Full Name")]
        public string FormalName
        {
            get { return FirstName + " " + LastName; }
        }

        [Display(Name = "Client Name")]
        public string SummaryName
        {
            get { return FirstName + " " + LastName[0] + "."; }
        }
        [Display(Name = "Client Name w/ DOB")]
        public string NameWithDOB 
        {
            get { return FirstName + " " + LastName[0] + ". (" + DOB + ")"; }
        }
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
        #endregion


        public int ID { get; set; }
        [Display(Name = "Age")]
        public string AgeSummary => (DOB == null) ? "Unknown" : Age;

        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot be more than 50 characters long.")]
        public string FirstName { get; set; } = ""; 

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(100, ErrorMessage = "Last name cannot be more than 100 characters long.")]
        public string LastName { get; set; } = "";

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date of Birth is required.")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateOnly? DOB { get; set; }

        [Display(Name = "URL to Medical Records")]
        [StringLength(100, ErrorMessage = "Last name cannot be more than 100 characters long.")]
        [Url]
        public string? MedicalHistoryURL { get; set; } = "";
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();



        #region Validation
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {

            if (DOB.GetValueOrDefault() > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult("Date of Birth cannot be in the future.", ["DOB"]);
            }
            if (DOB.GetValueOrDefault() < DateOnly.FromDateTime(DateTime.Today.AddYears(-98)) || DOB.GetValueOrDefault() > DateOnly.FromDateTime(DateTime.Today.AddYears(-8)))
            {
                yield return new ValidationResult("Age must be between 8-99 years old.", ["DOB"]);
            }
        }
        #endregion

    }
}
