using EdzoSeged.Models;
using Microsoft.EntityFrameworkCore;



namespace EdzoSeged.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        public DbSet<UserWorkoutSelection> UserWorkoutSelections { get; set; }
        public DbSet<ProgressRecord> ProgressRecords { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<UserHeight> UserHeights { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AppUser>().ToTable("AppUser"); 


            // Önkapcsolat: Coach - Trainees
            modelBuilder.Entity<AppUser>()
                .HasMany(u => u.Trainees)
                .WithOne(u => u.Coach)
                .HasForeignKey(u => u.CoachId)
                .OnDelete(DeleteBehavior.NoAction);

            // UserWorkoutSelection → WorkoutPlan kapcsolat
            modelBuilder.Entity<UserWorkoutSelection>()
                .HasOne(uws => uws.WorkoutPlan)
                .WithMany(wp => wp.UserWorkoutSelections)
                .HasForeignKey(uws => uws.WorkoutPlanId)
                .OnDelete(DeleteBehavior.NoAction);

            // E-mail cím legyen egyedi
            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            //  Case Sensitive
            modelBuilder.Entity<AppUser>()
                .Property(u => u.Username)
                .UseCollation("SQL_Latin1_General_CP1_CS_AS");
        }
    }
}



