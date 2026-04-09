using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.ViewModels
{
    public class ResetPinVM
    {
        public int StaffID { get; set; }

        public string StaffName { get; set; }

        [RegularExpression(@"^\d{4}$|^\d{6}$", ErrorMessage = "PIN must be exactly 4 or 6 digits.")]
        [DataType(DataType.Password)]
        public string NewPIN { get; set; }
    }
}
