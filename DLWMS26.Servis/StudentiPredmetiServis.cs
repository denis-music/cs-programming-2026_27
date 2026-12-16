using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    public class StudentiPredmetiServis
    {
        public void Add(StudentPredmet studentPredmet)
        {
            studentPredmet.Id = GetPosljednjiId() + 1;
            InMemoryDb.studentiPredmeti.Add(studentPredmet);
        }
        public int GetPosljednjiId()
        {
            return InMemoryDb.studentiPredmeti.Max(s => s.Id);
        }
        public List<StudentPredmet> GetByStudentId(int studentId)//1
        {
            return InMemoryDb.studentiPredmeti.Where(sp => sp.StudentId == studentId).ToList();
        }
        public List<StudentPredmet> GetAll()
        {
            return InMemoryDb.studentiPredmeti;
        }
    }


}
