using D2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace D2.Configurations
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.ID);
            builder.HasData(
            new Department { ID = 1, Name = "Computer Science", Manager = "Dr. Ali" },
            new Department { ID = 2, Name = "Information Systems", Manager = "Dr. Mona" },
            new Department { ID = 3, Name = "Software Engineering", Manager = "Dr. Ahmed" },
            new Department { ID = 4, Name = "Artificial Intelligence", Manager = "Dr. Sara" },
            new Department { ID = 5, Name = "Cyber Security", Manager = "Dr. Karim" }
        );

        }
    }
}
