using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class SessionSOAP
    {
        public int ID { get; set; }

        [Display(Name = "Goals")]
        [Required(ErrorMessage = "Goals is required.")]
        [MaxLength(255, ErrorMessage = "Limit of 255 characters for Goals.")]
        [DataType(DataType.MultilineText)]
        public string? Goals { get; set; } = "";

        [Display(Name = "Medical History")]
        [MaxLength(255, ErrorMessage = "Limit of 255 characters for Goals.")]
        [DataType(DataType.MultilineText)]
        public string HealthHistory { get; set; } = "";

        [Display(Name = "General Comments")]
        [MaxLength(255, ErrorMessage = "Limit of 255 characters for Goals.")]
        [DataType(DataType.MultilineText)]
        public string GeneralComments { get; set; } = "";


        [Display(Name = "Subjective Reports")]
        [Required(ErrorMessage = "Subjective reports is required.")]
        [MaxLength(255, ErrorMessage = "Limit of 255 characters for Subjective Reports.")]
        [DataType(DataType.MultilineText)]
        public string SubjectiveReports { get; set; } = "";

        [Display(Name = "Objective Findings")]
        [MaxLength(255, ErrorMessage = "Limit of 255 characters for Objective Findings.")]
        [DataType(DataType.MultilineText)]
        public string ObjectiveFindings { get; set; } = "";

        [Display(Name = "Plan")]
        [MaxLength(255, ErrorMessage = "Limit of 255 characters for Plan.")]
        [DataType(DataType.MultilineText)]
        public string Plan { get; set; } = "";

        public int SessionID { get; set; }
        public Session? Session { get; set; }

        public bool IsEmpty =>
            string.IsNullOrWhiteSpace(Goals) &&
            string.IsNullOrWhiteSpace(HealthHistory) &&
            string.IsNullOrWhiteSpace(SubjectiveReports) &&
            string.IsNullOrWhiteSpace(GeneralComments) &&
            string.IsNullOrWhiteSpace(ObjectiveFindings) &&
            string.IsNullOrWhiteSpace(Plan);


    }
}
