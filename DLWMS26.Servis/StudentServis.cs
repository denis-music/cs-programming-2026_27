using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    //CRUD - Create, Read, Update, Delete
    public class StudentServis
    {
        static List<Student> studenti = new List<Student>()
        {
            new Student { Id = 1, BrojIndeksa = "IB200001", Ime = "Goran", Prezime = "Skondric", Email = "goran.skondric@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 1, 1), Slika = null, Aktivan = true },
            new Student { Id = 2, BrojIndeksa = "IB200002", Ime = "Haris", Prezime = "Vejzovic", Email = "haris.vejzovic@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 2, 2), Slika = null, Aktivan = true },
            new Student { Id = 3, BrojIndeksa = "IB200003", Ime = "Amar", Prezime = "Azemovic", Email = "amar.azemovic@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 3, 3), Slika = null, Aktivan = true },
            new Student { Id = 4, BrojIndeksa = "IB200004", Ime = "Amina", Prezime = "Hodzic", Email = "amina.hodzic@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 4, 4), Slika = null, Aktivan = true },
        };

        public void Add(Student student)
        {
            student.Id = GetPosljednjiId() + 1;
            studenti.Add(student);
        }
        public void Update(Student student)
        {
            var postojeciStudent = studenti.Find(s => s.Id == student.Id);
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
            return studenti.Max(s => s.Id);
        }

        public List<Student> GetAll()
        {
            return studenti;
        }
        public Student? GetByIndeks(string indeks)//IB209002
        {
            return studenti.Find(s => s.BrojIndeksa == indeks);
        }
    }

    public class DrzavaServis
    {
        static List<Drzava> drzave  = new List<Drzava>()
        {
            new Drzava { Id = 1, Naziv = "Bosna i Hercegovina", Oznaka= "BiH", Aktivan = true },
            new Drzava { Id = 2, Naziv = "Srbija", Oznaka= "SRB", Aktivan = true },
            new Drzava { Id = 3, Naziv = "Hrvatska", Oznaka= "HRV", Aktivan = true },
            new Drzava { Id = 4, Naziv = "Crna Gora", Oznaka= "CG", Aktivan = true }
        };

        public void Add(Drzava drzava)
        {
            drzava.Id = GetPosljednjiId() + 1;
            drzave.Add(drzava);
        }

        public int GetPosljednjiId()
        {
            return drzave.Max(s => s.Id);
        }

        public List<Drzava> GetAll()
        {
            return drzave;
        }
        public Drzava? GetById(int id)
        {
            return drzave.Find(d => d.Id == id);
        }
    }

    public class SpolServis
    {
        static List<Spol> spolovi = new List<Spol>()
        {
            new Spol { Id = 108, Naziv = "Muški", Aktivan = true },
            new Spol { Id = 226, Naziv = "Ženski", Aktivan = true }
        };

        public void Add(Spol spol)
        {
            spol.Id = GetPosljednjiId() + 1;
            spolovi.Add(spol);
        }

        public int GetPosljednjiId()
        {
            return spolovi.Max(s => s.Id);
        }

        public List<Spol> GetAll()
        {
            return spolovi;
        }
        public Spol? GetById(int id)
        {
            return spolovi.Find(d => d.Id == id);
        }
    }
    public class GradServis
    {
        static List<Grad> gradovi = new List<Grad>()
        {
            new Grad { Id = 1, Naziv = "Sarajevo", DrzavaId = 1, Aktivan = true },
            new Grad { Id = 2, Naziv = "Beograd", DrzavaId = 2, Aktivan = true },
            new Grad { Id = 3, Naziv = "Zagreb", DrzavaId = 3, Aktivan = true },
            new Grad { Id = 4, Naziv = "Podgorica", DrzavaId = 4, Aktivan = true },
            new Grad { Id = 5, Naziv = "Mostar", DrzavaId = 1, Aktivan = true },
            new Grad { Id = 6, Naziv = "Banja Luka", DrzavaId = 1, Aktivan = true }
        };

        public void Add(Grad grad)
        {
            grad.Id = GetPosljednjiId() + 1;
            gradovi.Add(grad);
        }
        public List<Grad> GetByDrzavaId(int drzavaId)//1
        {
            return gradovi.Where(g => g.DrzavaId == drzavaId).ToList();
        }

        public int GetPosljednjiId()
        {
            return gradovi.Max(s => s.Id);
        }

        public List<Grad> GetAll()
        {
            return gradovi;
        }
        public Grad? GetById(int id)
        {
            return gradovi.Find(d => d.Id == id);
        }
    }
}
