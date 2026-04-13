using System.ComponentModel.DataAnnotations;

namespace MovementUnlimited_Remake.Models
{
    public class SessionType : Auditable
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Session type is required.")]
        [Display(Name = "Session Type")]
        public string Name { get; set; } = "";

        public ICollection<Session>? Sessions { get; set; } = new HashSet<Session>();
    }
}
