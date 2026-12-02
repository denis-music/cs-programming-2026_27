using DLWMS26.Servis;
using DLWMS26.WinApp.Helpers;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace DLWMS26.WinApp
{
    public partial class frmPrijava : Form
    {
        KorisnikServis db = new KorisnikServis();
        public frmPrijava()
        {
            InitializeComponent();
        }

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            var korisnickoIme = txtKorisnickoIme.Text;
            var lozinka = txtLozinka.Text;

            if (ValidanUnos())
            {
                var korisnik = db.GetByKorisnickoIme(korisnickoIme);
                if (korisnik != null)
                {
                    if (korisnik.Lozinka == lozinka)
                    {
                        Hide();

                        Aplikacija.PrijavljeniKorisnik = korisnik;

                        var glavna = new frmGlavna();
                        if (glavna.ShowDialog() == DialogResult.OK)
                        {
                            OcistiPolja();
                            Show();
                        }
                        else
                            Close();
                    }
                    else
                    {
                        MessageBox.Show("Pogresna lozinka");
                    }
                }
                else
                {
                    MessageBox.Show("Korisnik ne postoji");
                }
            }
        }

        private void OcistiPolja()
        {
            txtKorisnickoIme.Text = txtLozinka.Text = "";
        }

        private bool ValidanUnos()
        {
            return Validator.ObaveznoPolje(txtKorisnickoIme, err)
                && Validator.ObaveznoPolje(txtLozinka, err);
        }

        private void frmPrijava_Load(object sender, EventArgs e)
        {           
        }

        private void cmbJezik_SelectedIndexChanged(object sender, EventArgs e)
        {
            Resursi.PromijeniJezik(cmbJezik.Text.ToLower());
            PostaviJezik();
        }

        private void PostaviJezik()
        {
            lblKorisnickoIme.Text = Resursi.GetString(Kljucevi.UserName);
            lblLozinka.Text = Resursi.GetString(Kljucevi.Password);
        }
    }
}
