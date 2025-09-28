

using D2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D2.Configurations
{
    public class TraineeConfig : IEntityTypeConfiguration<Trainee>
    {
        public void Configure(EntityTypeBuilder<Trainee> builder)
        {
            builder.HasKey(t => t.ID);

            builder.HasOne(t => t.Department)
                 .WithMany(d => d.trainees)
                 .HasForeignKey(t => t.DeptId).OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
            new Trainee { ID = 1, Name = "Ali", Image = "ali.png", Address = "Cairo", Grade = 85, DeptId = 1 },
            new Trainee { ID = 2, Name = "Omar", Image = "omar.png", Address = "Alexandria", Grade = 90, DeptId = 2 },
            new Trainee { ID = 3, Name = "Laila", Image = "laila.png", Address = "Giza", Grade = 75, DeptId = 3 },
            new Trainee { ID = 4, Name = "Hana", Image = "hana.png", Address = "Mansoura", Grade = 95, DeptId = 4 },
            new Trainee { ID = 5, Name = "Mostafa", Image = "mostafa.png", Address = "Tanta", Grade = 80, DeptId = 5 }
        );
        }
    }
}
