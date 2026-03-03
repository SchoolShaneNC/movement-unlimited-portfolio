namespace MovementUnlimited_Remake.Models
{
    public class Apparatus
    {
        public int ID { get; set; }
        public string Name { get; set; } = "";
        public int SessionExerciseID { get; set; }
        public SessionExercise? SessionExercise { get; set; }
    }
}
