namespace D2.Models
{
    public class Course
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Degree { get; set; }
        public int MinDegree { get; set; }
        public int Hours { get; set; }

        //fk 
        public int? DeptId { get; set; }
        public Department Department    { get; set; }


        public ICollection<Instructor> instructors { get; set; } = new HashSet<Instructor>();
        public ICollection<CrsResult> CrsResults { get; set; } = new HashSet<CrsResult>();
    }
}
