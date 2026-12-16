namespace DLWMS26.Data.Models
{
    public class StudentPredmet
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int PredmetId { get; set; }
        public Predmet Predmet { get; set; }
        public double Ocjena { get; set; }
        public DateTime DatumPolaganja { get; set; }
    }


}
