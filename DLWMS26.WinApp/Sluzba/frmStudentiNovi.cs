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

        public frmStudentiNovi()
        {
            InitializeComponent();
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
                GenerisiBrojIndeksa();
                GeneriLozinku();
                //UcitajGradove();
                UcitajDrzave();
                UcitajSpolove();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UcitajSpolove()
        {
            cmbSpol.DataSource = spolServis.GetAll();
            cmbSpol.DisplayMember = "Naziv";
            cmbSpol.ValueMember = "Id";
        }

        private void UcitajDrzave()
        {
            cmbDrzava.DataSource = drzavaServis.GetAll();
            cmbDrzava.DisplayMember = "Naziv";
            cmbDrzava.ValueMember = "Id";
        }

        private void UcitajGradove(int drzavaId)
        {
            cmbGrad.DataSource = gradServis.GetByDrzavaId(drzavaId);
            cmbGrad.DisplayMember = "Naziv";
            cmbGrad.ValueMember = "Id";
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
                var student = new Student
                {
                    BrojIndeksa = txtBrojIndeksa.Text,
                    Ime = txtIme.Text,
                    Prezime = txtPrezime.Text,
                    Email = txtEmail.Text,
                    Lozinka = txtLozinka.Text,
                    DatumRodjenja = dtpDatumRodjenja.Value,
                    Slika = pbSlikaStudenta.Image,
                    Aktivan = cbAktivan.Checked
                };
                studentServis.Add(student);
                MessageBox.Show("Student je uspješno dodan.");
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
    }
}
