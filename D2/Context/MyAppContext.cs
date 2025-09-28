using D2.Configurations;
using D2.Models;
using Microsoft.EntityFrameworkCore;

namespace D2.Context
{
    public class MyAppContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => 
            optionsBuilder.UseSqlServer("Server=.;Database=MCVD2;Trusted_Connection=True;TrustServerCertificate=True");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CourseConfig());
            modelBuilder.ApplyConfiguration(new CrsResultConfig());
            modelBuilder.ApplyConfiguration(new InstructorConfig());
            modelBuilder.ApplyConfiguration(new DepartmentConfig());
            modelBuilder.ApplyConfiguration(new TraineeConfig());
        }
        public DbSet<Instructor> instructors {  get; set; }
         public DbSet<Course> courses {  get; set; }
         public DbSet<Department> departments {  get; set; }
         public DbSet<Trainee> trainees {  get; set; }
        public DbSet<CrsResult> crsResults {  get; set; }

    }
}
