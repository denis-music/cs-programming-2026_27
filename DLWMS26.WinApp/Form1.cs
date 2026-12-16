using DLWMS26.Data.Models;
using DLWMS26.Servis;

using Newtonsoft.Json;

using System.DirectoryServices;
using System.Dynamic;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace DLWMS26.WinApp
{
    public partial class Form1 : Form
    {
        StudentServis db = new StudentServis();
        /*
         //delegat
	    int (*ptr2)(int, int);
	*/


        //dogadjaj (event) = kupovina
        //umanjiti stanje na skladistu
        //pokrenuti proceduru pakovanja
        //pokrenuti proceduru slanja

        delegate void Skladiste(int kolicina);
        event Skladiste Kupovina;

        private int Stanje { get; set; } = 150;
        public void UmanjiStanje(int kolicina)
        {
            Stanje -= kolicina;
            txtStudenti.Text = $"Stanje na skladistu je: {Stanje}";
            Task.Delay(1000).Wait();
        }
        public void PokreniPakovanje(int kolicina)
        {
            txtStudenti.Text += $"\r\nPokrenuto pakovanje za {kolicina} proizvoda.";
            Task.Delay(1000).Wait();
        }

        public void PokreniSlanje(int kolicina)
        {
            txtStudenti.Text += $"\r\nPokrenuto slanje za {kolicina} proizvoda.";
            Task.Delay(1000).Wait();
        }

        public Form1()
        {
            InitializeComponent();

            Kupovina += UmanjiStanje;
            Kupovina += PokreniPakovanje;
            Kupovina += PokreniSlanje;            

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //List<Student> sviStudenti = db.GetAll();
            //PrikaziDetalje(sviStudenti);
            //db.Add(new Student { Ime = "Amar", Prezime = "Hodžić", BrojIndeksa = "IB123/2023" });
            //sviStudenti = db.GetAll();
            //PrikaziDetalje(sviStudenti);


            //Linq();
            DinamickiPodaci();
        }

        private async Task DinamickiPodaci()
        {
            dynamic predmet = new ExpandoObject();
            predmet.Naziv = "Programiranje 3";
            predmet.Opis = "Napredne tehnike programiranja";
            predmet.Semster = 6;
            predmet.Nastavnik = "Denis Hodžić";
            MessageBox.Show(predmet.Naziv);


            string json = @"{
  'userId': 1,
  'id': 1,
  'title': 'sunt aut facere repellat provident occaecati excepturi optio reprehenderit',
  'body': 'quia et suscipit\nsuscipit recusandae consequuntur expedita et cum'}";

        dynamic post = JsonConvert.DeserializeObject(json);
            MessageBox.Show(post.title.ToString());


            string adresaAPIa = @"https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.41&current=temperature_2m,wind_speed_10m&hourly=temperature_2m,relative_humidity_2m,wind_speed_10m";
            var client = new HttpClient();
            
            var odgovor = await client.GetAsync(adresaAPIa);

            string meteoPodaciJson = await odgovor.Content.ReadAsStringAsync();
            

            dynamic meteoObj = JsonConvert.DeserializeObject(meteoPodaciJson);
            MessageBox.Show(meteoObj.hourly.time[0].ToString() + " -> "
                            + meteoObj.hourly.temperature_2m[0].ToString());


            var meteoPodaci = JsonConvert.DeserializeObject<Root>(meteoPodaciJson);
            MessageBox.Show(meteoPodaci.hourly.time[0].ToString() + " -> "
                            + meteoPodaci.hourly.temperature_2m[0].ToString());


        }

        private void Linq()
        {
            /*             
                SELECT first_name, age, country
                FROM Customers
                where age > 25
             */
            List<int> bodovi = new List<int> { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

            var prolaz = (from bod in bodovi
                         where bod > 50
                         select bod).ToList();


            List<Student> sviStudenti = db.GetAll();
            var studentiSaAM = (from student in sviStudenti
                                  where student.Ime.ToLower().Contains("am")
                                  select student).ToList();

        }

        private void PrikaziDetalje(List<Student> sviStudenti)
        {
            txtStudenti.Text += "----------------------------------------\r\n";
            foreach (var student in sviStudenti)
                txtStudenti.Text += student + "\r\n";
        }

        private void btnKupovina_Click(object sender, EventArgs e)
        {
            int kolicina = int.Parse(txtKolicina.Text);
            Kupovina?.Invoke(kolicina);
        }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Current
    {
        public string time { get; set; }
        public int interval { get; set; }
        public double temperature_2m { get; set; }
        public double wind_speed_10m { get; set; }
    }

    public class CurrentUnits
    {
        public string time { get; set; }
        public string interval { get; set; }
        public string temperature_2m { get; set; }
        public string wind_speed_10m { get; set; }
    }

    public class Hourly
    {
        public List<string> time { get; set; }
        public List<double> temperature_2m { get; set; }
        public List<int> relative_humidity_2m { get; set; }
        public List<double> wind_speed_10m { get; set; }
    }

    public class HourlyUnits
    {
      //  public { get; set; }
        public string relative_humidity_2m { get; set; }
        public string time { get; set; }
        public string temperature_2m { get; set; }
        public string wind_speed_10m { get; set; }
    }

    public class Root
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
        public double generationtime_ms { get; set; }
        public int utc_offset_seconds { get; set; }
        public string timezone { get; set; }
        public string timezone_abbreviation { get; set; }
        public int elevation { get; set; }
        public CurrentUnits current_units { get; set; }
        public Current current { get; set; }
        public HourlyUnits hourly_units { get; set; }
        public Hourly hourly { get; set; }
    }


}
