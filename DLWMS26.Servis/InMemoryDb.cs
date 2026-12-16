using DLWMS26.Data.Models;

namespace DLWMS26.Servis
{
    public class InMemoryDb
    {
        public static List<Student> studenti = GenerisiStudente();
        public static List<Drzava> drzave = GenerisiDrzave();
        public static List<Grad> gradovi = GenerisiGradove();
        public static List<Spol> spolovi = GenerisiSpolove();
        public static List<Predmet> predmeti = GenerisiPredmete();
        public static List<StudentPredmet> studentiPredmeti = GenerisiStudentePredmete();

        private static List<StudentPredmet> GenerisiStudentePredmete()
        {
            return new List<StudentPredmet>()
            {
                new StudentPredmet { Id = 1, StudentId = 1, PredmetId = 1, DatumPolaganja = new DateTime(2023, 6, 1), Ocjena = 8 },
                new StudentPredmet { Id = 2, StudentId = 1, PredmetId = 2, DatumPolaganja = new DateTime(2023, 6, 15), Ocjena = 9 },
                new StudentPredmet { Id = 3, StudentId = 2, PredmetId = 1, DatumPolaganja = new DateTime(2023, 6, 10), Ocjena = 7 },
                new StudentPredmet { Id = 4, StudentId = 2, PredmetId = 3, DatumPolaganja = new DateTime(2023, 6, 20), Ocjena = 10 },
                new StudentPredmet { Id = 5, StudentId = 3, PredmetId = 2, DatumPolaganja = new DateTime(2023, 6, 5), Ocjena = 6 },
                new StudentPredmet { Id = 6, StudentId = 4, PredmetId = 4, DatumPolaganja = new DateTime(2023, 6, 25), Ocjena = 9 }
            };
        }

        private static List<Predmet> GenerisiPredmete()
        {
            return new List<Predmet>()
            {
                new Predmet { Id = 1, Oznaka = "PR1", Naziv = "Programiranje 1", Aktivan = true },
                new Predmet { Id = 2, Oznaka = "PR2", Naziv = "Programiranje 2", Aktivan = true },
                new Predmet { Id = 3, Oznaka = "PR3", Naziv = "Programiranje 3", Aktivan = true },
                new Predmet { Id = 4, Oznaka = "PR4", Naziv = "Programiranje 4", Aktivan = true },
                new Predmet { Id = 5, Oznaka = "PR5", Naziv = "Programiranje 5", Aktivan = true }
            };
        }

        private static List<Spol> GenerisiSpolove()
        {
            return new List<Spol>()
            {
                new Spol { Id = 1, Naziv = "Muški", Aktivan = true },
                new Spol { Id = 2, Naziv = "Ženski", Aktivan = true }
            };
        }

        private static List<Grad> GenerisiGradove()
        {
            return new List<Grad>()
            {
                new Grad { Id = 1, Naziv = "Sarajevo", DrzavaId = 1, Aktivan = true },
                new Grad { Id = 2, Naziv = "Beograd", DrzavaId = 2, Aktivan = true },
                new Grad { Id = 3, Naziv = "Zagreb", DrzavaId = 3, Aktivan = true },
                new Grad { Id = 4, Naziv = "Podgorica", DrzavaId = 4, Aktivan = true },
                new Grad { Id = 5, Naziv = "Mostar", DrzavaId = 1, Aktivan = true },
                new Grad { Id = 6, Naziv = "Banja Luka", DrzavaId = 1, Aktivan = true }
            };
        }

        private static List<Drzava> GenerisiDrzave()
        {
            return new List<Drzava>()
            {
                new Drzava { Id = 1, Naziv = "Bosna i Hercegovina", Oznaka= "BiH", Aktivan = true },
                new Drzava { Id = 2, Naziv = "Srbija", Oznaka= "SRB", Aktivan = true },
                new Drzava { Id = 3, Naziv = "Hrvatska", Oznaka= "HRV", Aktivan = true },
                new Drzava { Id = 4, Naziv = "Crna Gora", Oznaka= "CG", Aktivan = true }
            };
        }

        private static List<Student> GenerisiStudente()
        {
            return new List<Student>()
        {
            new Student { Id = 1, BrojIndeksa = "IB200001", Ime = "Goran", Prezime = "Skondric", Email = "goran.skondric@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 1, 1), Slika = null, Aktivan = true },
            new Student { Id = 2, BrojIndeksa = "IB200002", Ime = "Haris", Prezime = "Vejzovic", Email = "haris.vejzovic@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 2, 2), Slika = null, Aktivan = true },
            new Student { Id = 3, BrojIndeksa = "IB200003", Ime = "Amar", Prezime = "Azemovic", Email = "amar.azemovic@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 3, 3), Slika = null, Aktivan = true },
            new Student { Id = 4, BrojIndeksa = "IB200004", Ime = "Amina", Prezime = "Hodzic", Email = "amina.hodzic@edu.fit.ba", Lozinka = "password", DatumRodjenja = new DateTime(2000, 4, 4), Slika = null, Aktivan = true },
        };
        }
    }
}
