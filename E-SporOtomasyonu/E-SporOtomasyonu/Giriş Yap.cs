using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace E_SporOtomasyonu
{
    public partial class Giriş_Yap : Form
    {
        SqlConnection baglanti = new SqlConnection("Server=.;Database=ESporDB;Trusted_Connection=True;");
        public Giriş_Yap()
        {
            InitializeComponent();
            txtSifre.PasswordChar = '*'; // Şifreyi gizle
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                string sorgu = "SELECT * FROM Kullanicilar WHERE KullaniciAd=@p1 AND Sifre=@p2";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@p1", txtKullaniciAd.Text);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    this.Hide(); // Giriş ekranını gizle
                    AnaMenu ana = new AnaMenu();
                    ana.Show();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) { MessageBox.Show("Bağlantı Hatası: " + ex.Message); }
            finally { baglanti.Close(); }
        }
    }
}
