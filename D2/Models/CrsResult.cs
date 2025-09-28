namespace D2.Models
{
    public class CrsResult
    {
        public int Id { get; set; }

        public int Degree { get; set; }


        //fk
        public int? CrsId { get; set; }
        public Course Course { get; set; }

        //fk
        public int? TraineeId { get; set; }
        public Trainee Trainee { set; get; }
    }
}
