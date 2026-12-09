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
    public partial class frmStudentiNovi : Form
    {

        StudentServis studentServis = new StudentServis();
        DrzavaServis drzavaServis = new DrzavaServis();
        GradServis gradServis = new GradServis();
        SpolServis spolServis = new SpolServis();
        private Student student;
        
        public frmStudentiNovi(Student ? odabraniStudent = null)
        {
            InitializeComponent();
            student = odabraniStudent ?? new Student();
        }

        private void btnUcitajSliku_Click(object sender, EventArgs e)
        {
            if (ofdSlikaStudenta.ShowDialog() == DialogResult.OK)
            {
                pbSlikaStudenta.Image = Image.FromFile(ofdSlikaStudenta.FileName);
            }
        }

        private void frmStudentiNovi_Load(object sender, EventArgs e)
        {
            try
            {
                UcitajDrzave();
                UcitajSpolove();
                if (student.Id > 0)
                    UcitajPodatkeOStudentu();
                else
                { 
                    GenerisiBrojIndeksa();
                    GeneriLozinku();
                }
                //UcitajGradove();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UcitajPodatkeOStudentu()
        {
            pbSlikaStudenta.Image = student.Slika;
            txtIme.Text = student.Ime;
            txtPrezime.Text = student.Prezime;
            txtBrojIndeksa.Text = student.BrojIndeksa;
            cmbSpol.SelectedItem = student.Spol;
            cmbGrad.SelectedItem = student.Grad;          
            txtEmail.Text = student.Email;
            txtLozinka.Text = student.Lozinka;
            dtpDatumRodjenja.Value = student.DatumRodjenja;
            cbAktivan.Checked = student.Aktivan;
        }

        private void GeneriLozinku(int brojZnakova = 15)
        {
            string znakovi = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789*/_+-!$%&()=";
            StringBuilder lozinka = new StringBuilder();//Ifh3*/M
            Random random = new Random();
            for (int i = 0; i < brojZnakova; i++)
            {
                int naredniZnak = random.Next(znakovi.Length);//50... 23, 7
                lozinka.Append(znakovi[naredniZnak]);
            }
            txtLozinka.Text = lozinka.ToString();
        }

        private void GenerisiEmail()
        {
            txtEmail.Text = $"{txtIme.Text.ToLower()}.{txtPrezime.Text.ToLower()}@edu.fit.ba";
        }

        private void GenerisiBrojIndeksa()
        {
            var indeks = (studentServis.GetPosljednjiId() + 1).ToString().PadLeft(4, '0');
            txtBrojIndeksa.Text = $"IB{DateTime.Now.Year % 100}{indeks}";
        }

        private void txtIme_TextChanged(object sender, EventArgs e)
        {
            GenerisiEmail();
        }

        private void txtPrezime_TextChanged(object sender, EventArgs e)
        {
            GenerisiEmail();
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            if (ValidanUnos())
            {
                var spol = cmbSpol.SelectedItem as Spol;
                var grad = cmbGrad.SelectedItem as Grad;
                var drzava = cmbDrzava.SelectedItem as Drzava;

               
                    student.Ime = txtIme.Text;
                    student.Prezime = txtPrezime.Text;
                    student.BrojIndeksa = txtBrojIndeksa.Text;
                    student.Spol = spol;
                    student.SpolId = spol.Id;
                    student.Grad = grad;
                    student.GradId = grad.Id;                    
                    student.Email = txtEmail.Text;
                    student.Lozinka = txtLozinka.Text;
                    student.DatumRodjenja = dtpDatumRodjenja.Value;
                    student.Slika = pbSlikaStudenta.Image;
                    student.Aktivan = cbAktivan.Checked;

                string poruka = $"Student je uspješno" +
                    $"{(student.Id == 0 ?  " dodat" : " ažuriran")}";

                poruka = $"Student je uspješno " +
                    $"{(student.Id == 0 
                    ? Resursi.GetString(Kljucevi.Added).ToLower() 
                    : Resursi.GetString(Kljucevi.Updated).ToLower())}";


                if (student.Id == 0)
                    studentServis.Add(student);
                else
                    studentServis.Update(student);

                MessageBox.Show(poruka, 
                    Resursi.GetString(Kljucevi.Information), 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information
                    );

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidanUnos()
        {
            return Validator.ObaveznoPolje(txtIme, err)
                && Validator.ObaveznoPolje(txtPrezime, err)
                && Validator.ObaveznoPolje(txtBrojIndeksa, err)
                && Validator.ObaveznoPolje(txtEmail, err)
                && Validator.ObaveznoPolje(cmbGrad, err)
                && Validator.ObaveznoPolje(cmbSpol, err)
                && Validator.ObaveznoPolje(pbSlikaStudenta, err)
                && Validator.ObaveznoPolje(txtLozinka, err);
        }

        private void cmbDrzava_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcitajGradove((cmbDrzava.SelectedItem as Drzava).Id);
        }

        private void pbSlikaStudenta_Click(object sender, EventArgs e)
        {

        }
        private void UcitajSpolove()
        {
            cmbSpol.UcitajPodatke(spolServis.GetAll());
            //cmbSpol.DataSource = spolServis.GetAll();
            //cmbSpol.DisplayMember = "Naziv";
            //cmbSpol.ValueMember = "Id";
        }

        private void UcitajDrzave()
        {
            cmbDrzava.UcitajPodatke(drzavaServis.GetAll());
            //cmbDrzava.DataSource = drzavaServis.GetAll();
            //cmbDrzava.DisplayMember = "Naziv";
            //cmbDrzava.ValueMember = "Id";
        }

        private void UcitajGradove(int drzavaId)
        {
            cmbGrad.UcitajPodatke(gradServis.GetByDrzavaId(drzavaId));
            //cmbGrad.DataSource = gradServis.GetByDrzavaId(drzavaId);
            //cmbGrad.DisplayMember = "Naziv";
            //cmbGrad.ValueMember = "Id";
        }
    }

    public static class Extents
    {
        public static void UcitajPodatke<T>(this ComboBox cmb, List<T> dataSource, string valueMember = "Id", string displayMember = "Naziv")
        {
            cmb.DataSource = dataSource;
            cmb.DisplayMember = displayMember;
            cmb.ValueMember = valueMember;
        }
    }
}
