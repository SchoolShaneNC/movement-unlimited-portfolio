using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class ResetPinVM
    {
        public int StaffID { get; set; }

        public string StaffName { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string NewPIN { get; set; }
    }
}
