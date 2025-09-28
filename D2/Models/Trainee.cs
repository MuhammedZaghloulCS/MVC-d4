namespace D2.Models
{
    public class Trainee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }

        public string Address { get; set; }
        public int Grade { get; set; }


        //fk
        public int? DeptId { get; set; }
        public Department Department { get; set; }

        public ICollection<CrsResult> CrsResults { get; set; } = new HashSet<CrsResult>();

    }
}
