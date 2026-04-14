using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class Session : Auditable
    {
        public int ID { get; set; }


        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Session date is required.")]
        [Display(Name = "Session Date")]
        public DateTime SessionDate { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [Display(Name = "Status")]
        public SessionStatus SessionStatus { get; set; }
        public int SessionTypeID { get; set; }

        [Display(Name = "Session Type")]
        public SessionType? SessionType { get; set; }

        public Template Template { get; set; }

        #region Admin Notes
        [Display(Name = "Admin Notes")]
        [StringLength(500, ErrorMessage = "Note cannot be more than 500 characters long.")]
        public string? AdminNote { get; set; } = "";

        [Display(Name = "Admin Initial")]
        public string? AdminInitial { get; set; } = "";

        [Display(Name = "Paid")]
        public bool IsPaid { get; set; } = false;

        [Display(Name = "Cancelled")]
        public bool IsCancelled { get; set; } = false;
        #endregion

        #region Default Session Status
        [Required(ErrorMessage = "Session Per Week is required.")]
        [Display(Name = "Session Per Week")]
        public int SessionPerWeek { get; set; }

        [Display(Name = "Next Appointment Booked")]
        public bool HasNextAppointment { get; set; }


        [Display(Name = "Communication Progress")]
        public bool HasCommProgress { get; set; }

        [Display(Name = "Referred Externally")]
        public bool IsReferredExternally { get; set; }

        [Display(Name = "Referred By")]
        public string? ReferredBy { get; set; } = "";

        [Display(Name = "Ready To Progress")]
        public bool IsReadyToProgress { get; set; }

        [Display(Name = "Course Correction Needed")]
        public bool IsCourseCorrectionNeed { get; set; }

        [Display(Name = "Team Consult")]
        public bool IsTeamConsult { get; set; }
        #endregion

        #region Physio Session Status
        [Display(Name = "Ongoing Amount Used")]
        public double? OngoingAmountUsed { get; set; }


        [Display(Name = "Insurance Company")]
        public string? InsuranceCompany { get; set; } = "";


        [Display(Name = "Amount Per Year")]
        public double? CoverageAmountPerYear { get; set; }


        [Display(Name = "Physiotherapist")]
        public string? PhysioTherapist { get; set; } = "";

        //get clarification on if this is date it resets
        [Display(Name = "Coverage Resets")]
        public DateTime? CoverageResets { get; set; }
        //get clarification
        [Display(Name = "Coverage Shared")]
        public string? CoverageShared { get; set; } = "";

        [Display(Name = "Communicated With Physio")]
        public bool HasCommWithPhysio { get; set; } = false;

        [Display(Name = "Communicated With Physio through:")]
        public CommWithPhysio CommWithPhysio { get; set; }
        #endregion

        public SessionSOAP? SessionSOAP { get; set; }

        #region Session Settings
        [Display(Name = "Gear Bar")]
        public int? GearBar { get; set; }

        [Display(Name = "Stopper Setting")]
        public int? StopperSetting { get; set; }

        [Display(Name = "Head Rest")]
        public string? HeadRest { get; set; } = "";

        [Display(Name = "Strap or Handle")]
        public StrapHandle? StrapHandle { get; set; }

        [Display(Name = "Towel")]
        public bool HasTowel { get; set; }

        [Display(Name = "Posture Pillow")]
        public bool HasPosturePillow { get; set; }


        [Display(Name = "Head Pad")]
        public bool HasHeadPad { get; set; }

        [Display(Name = "Rubber Pads")]
        public bool HasRubberPads { get; set; }

        #endregion
        public virtual List<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();

        [Required(ErrorMessage = "Client name is required.")]
        public int ClientID { get; set; }
        public Client? Client { get; set; }

        [Required(ErrorMessage = "Staff name is required.")]
        public int StaffID { get; set; }
        public Staff? Staff { get; set; }
        public int? GroupID { get; set; }

    }

    public enum StrapHandle
    {
        Strap,
        Handle
    }
    public enum SessionStatus
    {
        Completed,
        [Display(Name = "Incomplete - Staff Section")]
        Incomplete,
        Cancelled,
        Archived
    }

    public enum CommWithPhysio
    {
        Email,
        Phone,
        InPerson
    }

    public enum Template
    {
        Private,
        Physio,
        SemiPrivate
    }

    public class SessionGroup
    {
        public int ID { get; set; }
    }
}
