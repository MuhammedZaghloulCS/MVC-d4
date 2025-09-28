using D2.Models;

namespace D2.ViewModels
{
    public class InstructorWithCourseAndDept
    {

        public int ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }

        public int Salary { get; set; }
        public string Address { get; set; }

        //fk
        public int? DeptId { get; set; }
        public List<Department> Departments { get; set; }

        //fk
        public int? CrsId { get; set; }
        public List<Course> Courses { get; set; }

    }
}
