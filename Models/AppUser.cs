using System.ComponentModel.DataAnnotations;

namespace EdzoSeged.Models
{

    public class AppUser
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string Username { get; set; }

        [MaxLength(255)]
        public string Email { get; set; }

        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "";
        public string Gender { get; set; } = "";

        public int Age { get; set; }

        public int? CoachId { get; set; }
        public AppUser? Coach { get; set; }
        public List<AppUser>? Trainees { get; set; }

        // Kapcsolatok
        public List<WorkoutPlan>? WorkoutPlans { get; set; }
        public List<UserWorkoutSelection>? UserWorkoutSelections { get; set; }
        public List<ProgressRecord>? ProgressRecords { get; set; }
    }
}
