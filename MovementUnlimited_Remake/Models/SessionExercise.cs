using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovementUnlimited_Remake.Models
{
    public class SessionExercise
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Display(Name = "Spring")]
        [Required(ErrorMessage = "Spring is required.")]
        [MaxLength(255, ErrorMessage = "Srping cannot exceed 255 characters.")]
        [DataType(DataType.MultilineText)]
        public string Spring { get; set; } = "";

        [Display(Name = "Exercise")]
        [Required(ErrorMessage = "Exercise is required.")]
        [MaxLength(255, ErrorMessage = "Exercise cannot exceed 255 characters.")]
        [DataType(DataType.MultilineText)]
        public string Exercise { get; set; } = "";

        [Display(Name = "Comments")]
        [Required(ErrorMessage = "Comments is required.")]
        [MaxLength(255, ErrorMessage = "Comments cannot exceed 255 characters.")]
        [DataType(DataType.MultilineText)]
        public string Comments { get; set; } = "";
        public int SessionID { get; set; }
        public Session? Session { get; set; }

        public int ApparatusID { get; set; }
        public Apparatus? Apparatus { get; set; }
        public int PropID { get; set; }
        public Prop? Prop { get; set; }

        public bool IsEmpty =>
            string.IsNullOrWhiteSpace(Exercise) &&
            string.IsNullOrWhiteSpace(Spring) &&
            string.IsNullOrWhiteSpace(Comments) &&
            ApparatusID == null &&
            PropID == null;


    }

    public class Apparatus
    {
        public int ID { get; set; }

        [Display(Name = "Apparatus")]
        [Required(ErrorMessage = "Apparatus is required.")]
        [MaxLength(255, ErrorMessage = "Comments cannot exceed 255 characters.")]
        [DataType(DataType.MultilineText)]
        public string Name { get; set; } = "";
        public ICollection<SessionExercise> SessionExercises { get; set; } = new HashSet<SessionExercise>();
    }


    public class Prop
    {
        public int ID { get; set; }
        [Display(Name = "Prop")]
        [Required(ErrorMessage = "Prop is required.")]
        [MaxLength(255, ErrorMessage = "Prop cannot exceed 255 characters.")]
        [DataType(DataType.MultilineText)]
        public string Name { get; set; } = "";
        public ICollection<SessionExercise> SessionExercises { get; set; } = new HashSet<SessionExercise>();

    }

}
