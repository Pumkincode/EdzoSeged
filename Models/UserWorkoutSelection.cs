namespace EdzoSeged.Models
{
    public class UserWorkoutSelection
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public AppUser? User { get; set; }
        public int WorkoutPlanId { get; set; }
        public WorkoutPlan? WorkoutPlan { get; set; }
        public DateTime SelectedDate { get; set; } = DateTime.UtcNow;
    }
}
