using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_SporOtomasyonu
{
    public partial class AnaMenu : Form
    {
        public AnaMenu()
        {
            InitializeComponent();
        }

        private void btnAntrenor_Click(object sender, EventArgs e)
        {
            AntrenorForm frm = new AntrenorForm();
            frm.ShowDialog();
        }

        private void btnUyeler_Click(object sender, EventArgs e)
        {
            UyeForm frm = new UyeForm();
            frm.ShowDialog();
        }

        private void btnYonetici_Click(object sender, EventArgs e)
        {
            YoneticiForm frm = new YoneticiForm();
            frm.ShowDialog();
        }

        private void btnTurnuva_Click(object sender, EventArgs e)
        {
            TurnuvaForm frm = new TurnuvaForm();
            frm.ShowDialog();
        }

        private void btnIstatislik_Click(object sender, EventArgs e)
        {
            IstatislikForm frm = new IstatislikForm();
            frm.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Uygulamayı tamamen kapatmak için
        }

        private void AnaMenu_Load(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
