using MovementUnlimited_Remake.Models;

namespace MovementUnlimited_Remake.ViewModels
{
    public class SemiPrivateVM
    {
        public List<SessionExerciseVM> Sessions { get; set; } = new List<SessionExerciseVM>();
        public SessionSOAP SessionSOAP { get; set; }
        public List<SessionExercise> SessionExercises { get; set; } = new List<SessionExercise>();

    }
}
