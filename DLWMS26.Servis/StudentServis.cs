using DLWMS26.Data.Models;

using System.Reflection.Emit;

namespace DLWMS26.Servis
{  

    //CRUD - Create, Read, Update, Delete
    public class StudentServis 
    {
        public void Add(Student student)
        {
            student.Id = GetPosljednjiId() + 1;
            InMemoryDb.studenti.Add(student);
        }
        public void Update(Student student)
        {
            var postojeciStudent = InMemoryDb.studenti.Find(s => s.Id == student.Id);
            if (postojeciStudent != null)
            {
                postojeciStudent.Ime = student.Ime;
                postojeciStudent.Prezime = student.Prezime;
                postojeciStudent.BrojIndeksa = student.BrojIndeksa;
                postojeciStudent.Spol = student.Spol;
                postojeciStudent.SpolId = student.SpolId;
                postojeciStudent.Grad = student.Grad;
                postojeciStudent.GradId = student.GradId;
                postojeciStudent.Email = student.Email;
                postojeciStudent.Lozinka = student.Lozinka;
                postojeciStudent.DatumRodjenja = student.DatumRodjenja;
                postojeciStudent.Slika = student.Slika;
                postojeciStudent.Aktivan = student.Aktivan;
            }
        }
        public int GetPosljednjiId() {
            return InMemoryDb.studenti.Max(s => s.Id);
        }

        public List<Student> GetAll()
        {
            return InMemoryDb.studenti;
        }
        public Student? GetByIndeks(string indeks)//IB209002
        {
            return InMemoryDb.studenti.Find(s => s.BrojIndeksa == indeks);
        }
    }


}
