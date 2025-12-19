using System.ComponentModel.DataAnnotations.Schema;

namespace EdzoSeged.Models
{
    public class WorkoutPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int BurnedCalories { get; set; }
        public int DurationMinutes { get; set; }
        public string Difficulty { get; set; } = "";

       
        public string ExercisesList { get; set; } = "";


    

        // Itt vannak a valós gyakorlat rekordok
        public List<Exercise> Exercises { get; set; } = new List<Exercise>();
        public string Type { get; set; } = "";
        public int CoachId { get; set; } // melyik edző készítette
        public AppUser? Coach { get; set; }
        public List<UserWorkoutSelection>? UserWorkoutSelections { get; set; }
 
    }
}

