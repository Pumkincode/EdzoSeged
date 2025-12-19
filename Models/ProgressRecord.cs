namespace EdzoSeged.Models
{
    public class ProgressRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public AppUser? User { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public double WeightKg { get; set; }
        public int DailyCalories { get; set; }
        public int? PersonalRecord { get; set; } 

    }
}
