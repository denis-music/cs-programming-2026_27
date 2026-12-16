using DLWMS26.Data.Models;
using DLWMS26.Servis;
using DLWMS26.WinApp.Helpers;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DLWMS26.WinApp.Sluzba
{
    public partial class frmStudentiPretraga : Form
    {

        StudentServis db = new StudentServis();

        public frmStudentiPretraga()
        {
            InitializeComponent();
            dgvStudenti.AutoGenerateColumns = false;

            Resursi.PromijeniJezik(Aplikacija.PodrazumijevaniJezik);
        }

        private void frmStudentiPretraga_Load(object sender, EventArgs e)
        {
            try
            {
                TestirajKomunikacijuSaBazom();
                //UcitajStudente();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TestirajKomunikacijuSaBazom()
        {
            DLWMSDbContext db = new DLWMSDbContext();
            var predmeti = db.Predmeti.ToList();
            MessageBox.Show($"U bazi dostupno {predmeti.Count} predmeta");
        }

        private void UcitajStudente(List<Student> studenti = null)
        {
            dgvStudenti.DataSource = null;
            dgvStudenti.DataSource = studenti ?? db.GetAll();
        }

        private void btnNoviStudent_Click(object sender, EventArgs e)
        {
            var noviStudent = new frmStudentiNovi();
            if (noviStudent.ShowDialog() == DialogResult.OK)
            {
                UcitajStudente();
            }
        }

        private void txtPretraga_TextChanged(object sender, EventArgs e)
        {
            string filter = txtPretraga.Text.ToLower();//G => g
                                                       //var rezultatPretrage = db.GetAll()
                                                       //    .Where(s => s.Ime.ToLower().Contains(filter) ||
                                                       //                s.Prezime.ToLower().Contains(filter) ||
                                                       //                s.BrojIndeksa.ToLower().Contains(filter)).ToList();

            var rezultatPretrage = (from student in db.GetAll()
                                   where student.Ime.ToLower().Contains(filter) ||
                                         student.Prezime.ToLower().Contains(filter) ||
                                         student.BrojIndeksa.ToLower().Contains(filter)
                                   select student).ToList();

            UcitajStudente(rezultatPretrage);

        }

        private void dgvStudenti_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var odabraniStudent = dgvStudenti.SelectedRows[0].DataBoundItem as Student;
            if(odabraniStudent != null)
            {
                Form forma = null;

                if(e.ColumnIndex==6)
                    forma = new frmStudentiPredmeti(odabraniStudent);
                else 
                    forma = new frmStudentiNovi(odabraniStudent);
                forma.ShowDialog();
            }
        }
    }
}
