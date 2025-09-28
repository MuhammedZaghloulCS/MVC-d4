using D2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D2.Configurations
{
    public class InstructorConfig : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.ID);

            builder.HasOne(i => i.course)
                .WithMany(c => c.instructors)
                .HasForeignKey(i => i.CrsId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i=>i.Department)
                .WithMany(d=>d.instructors)
                .HasForeignKey(i => i.DeptId).OnDelete(DeleteBehavior.Restrict);

            builder.HasData(new Instructor
            {
                ID = 1,
                Name = "Ahmed Ali",
                Image = "ahmed.png",
                Salary = 5000,
                Address = "Cairo",
                
            },
    new Instructor
    {
        ID = 2,
        Name = "Sara Mohamed",
        Image = "sara.png",
        Salary = 5500,
        Address = "Alexandria",
        
    },
    new Instructor
    {
        ID = 3,
        Name = "Hossam Khaled",
        Image = "hossam.png",
        Salary = 6000,
        Address = "Giza",
        
    },
    new Instructor
    {
        ID = 4,
        Name = "Mona Samir",
        Image = "mona.png",
        Salary = 5200,
        Address = "Mansoura",
        
    },
    new Instructor
    {
        ID = 5,
        Name = "Tamer Youssef",
        Image = "tamer.png",
        Salary = 5800,
        Address = "Aswan",
  
        
    });
        }
    }
}
