namespace D2.Models
{
    public class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }


        public ICollection<Trainee> trainees { get; set; } = new HashSet<Trainee>();
        public ICollection<Course> courses { get; set; } = new HashSet<Course>();
        public ICollection<Instructor> instructors { get; set; } = new HashSet<Instructor>();

    }
}
