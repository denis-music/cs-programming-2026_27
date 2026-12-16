using DLWMS26.Data.Models;
using DLWMS26.Servis;
using DLWMS26.WinApp.Helpers;

namespace DLWMS26.WinApp.Sluzba
{
    public partial class frmStudentiPredmeti : Form
    {
        private Student student;
        PredmetServis predmetServis = new PredmetServis();
        StudentiPredmetiServis studentiPredmetiServis = new StudentiPredmetiServis();

        public frmStudentiPredmeti(Student student)
        {
            InitializeComponent();
            this.student = student;
        }

        private void frmStudentiPredmeti_Load(object sender, EventArgs e)
        {
            try
            {
                UcitajPredmete();
                UcitajPolozenePredmete();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UcitajPolozenePredmete()
        {
            dgvPolozeniPredmeti.DataSource = null;
            dgvPolozeniPredmeti.DataSource = studentiPredmetiServis.GetByStudentId(student.Id);
        }

        private void UcitajPredmete()
        {
            cmbPredmeti.UcitajPodatke(predmetServis.GetAll());
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (ValidanUnos())
            {      
                var predmet = cmbPredmeti.SelectedItem as Predmet;

                var polozeni = new StudentPredmet
                {
                    StudentId = student.Id,
                    Student = student,
                    PredmetId = predmet.Id,
                    Predmet = predmet,
                    DatumPolaganja = dtpDatumPolaganja.Value,
                    Ocjena = int.Parse(cmbOcjene.Text)
                };
                studentiPredmetiServis.Add(polozeni);
                UcitajPolozenePredmete();
            }
        }

        private bool ValidanUnos()
        {
            return Validator.ObaveznoPolje(cmbPredmeti,err);
        }
    }
}
