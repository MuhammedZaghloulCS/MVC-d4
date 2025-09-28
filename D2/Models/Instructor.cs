using System.ComponentModel.DataAnnotations.Schema;

namespace D2.Models
{
    public class Instructor
    {

        public int ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }

        public int Salary { get; set; }
        public string Address { get; set; }

        //fk
        public int? DeptId { get; set; }
        public Department Department { get; set; }

        //fk
        public int? CrsId { get; set; }
        public Course course { get; set; }
    }
}
