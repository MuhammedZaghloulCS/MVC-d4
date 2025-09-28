using D2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D2.Configurations
{
    public class CrsResultConfig : IEntityTypeConfiguration<CrsResult>
    {
        public void Configure(EntityTypeBuilder<CrsResult> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(crsr => crsr.Trainee)
                .WithMany(t => t.CrsResults)
                .HasForeignKey(crsr => crsr.TraineeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(crsr => crsr.Course)
              .WithMany(t => t.CrsResults)
              .HasForeignKey(crsr => crsr.CrsId).OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
            new CrsResult { Id = 1, Degree = 85, CrsId = 1, TraineeId = 1 },
            new CrsResult { Id = 2, Degree = 90, CrsId = 2, TraineeId = 2 },
            new CrsResult { Id = 3, Degree = 75, CrsId = 3, TraineeId = 3 },
            new CrsResult { Id = 4, Degree = 95, CrsId = 4, TraineeId = 4 },
            new CrsResult { Id = 5, Degree = 80, CrsId = 5, TraineeId = 5 }
        );
        }
    }
}
