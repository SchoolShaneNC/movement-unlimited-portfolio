using MovementUnlimited_Remake.Models;

namespace MovementUnlimited_Remake.ViewModels
{
    public class SessionExerciseVM
    {
        public Session Session { get; set; }
        public SessionSOAP SessionSOAP { get; set; }
        public List<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();

        public int? ApparatusID { get; set; }
        public int? PropID { get; set; }

        public int ClientID { get; set; }
        public SessionStatus SessionStatus { get; set; }

    }
}
