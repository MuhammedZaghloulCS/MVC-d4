using D2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D2.Configurations
{
    public class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.ID);

            builder.HasOne(c => c.Department)
                .WithMany(d => d.courses)
                .HasForeignKey(c => c.ID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
            new Course { ID = 1, Name = "C# Programming", Degree = 100, MinDegree = 50, Hours = 40, DeptId = 1 },
            new Course { ID = 2, Name = "Databases", Degree = 100, MinDegree = 50, Hours = 45, DeptId = 2 },
            new Course { ID = 3, Name = "Operating Systems", Degree = 100, MinDegree = 50, Hours = 35, DeptId = 3 },
            new Course { ID = 4, Name = "Machine Learning", Degree = 100, MinDegree = 60, Hours = 50, DeptId = 4 },
            new Course { ID = 5, Name = "Network Security", Degree = 100, MinDegree = 55, Hours = 30, DeptId = 5 }
        );

        }
    }
}
