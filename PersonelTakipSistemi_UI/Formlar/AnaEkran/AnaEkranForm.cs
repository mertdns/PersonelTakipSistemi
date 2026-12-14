using PersonelTakipSistemi_UI.Formlar.Bolumler;
using PersonelTakipSistemi_UI.Formlar.Personeller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PersonelTakipSistemi_UI.Formlar.AnaEkran
{
    public partial class AnaEkranForm : Form
    {
        public AnaEkranForm()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnPersonelIslemleri_Click(object sender, EventArgs e)
        {
            using PersonellerForm personellerForm = new PersonellerForm();
            personellerForm.ShowDialog();
        }

        private void btnBolumIslemleri_Click(object sender, EventArgs e)
        {
            using BolumlerForm bolumlerForm = new BolumlerForm();
            bolumlerForm.ShowDialog();
        }
    }
}
