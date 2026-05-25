using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace E_SporOtomasyonu
{
    public partial class IstatislikForm : Form
    {
        public IstatislikForm()
        {
            InitializeComponent();
        }

        // Veritabanı bağlantınız
        SqlConnection baglanti = new SqlConnection("Server=.;Database=ESporDB;Trusted_Connection=True;");

        private void IstatislikForm_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();

                // 1. DATA GRID VIEW'I DOLDURMA
                SqlDataAdapter da = new SqlDataAdapter("SELECT UyeAdi, ToplamSaat, TurnuvaSayisi, KazandigiOdul, BasariPuani FROM Uyeler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;


                // 2. SOL ALTTAKİ SAYAÇLARI DOLDURMA
                SqlCommand cmdSaat = new SqlCommand("SELECT ISNULL(SUM(ToplamSaat), 0) FROM Uyeler", baglanti);
                lblToplamSaat.Text = cmdSaat.ExecuteScalar().ToString();

                SqlCommand cmdTurnuva = new SqlCommand("SELECT ISNULL(SUM(TurnuvaSayisi), 0) FROM Uyeler", baglanti);
                int toplamTurnuva = Convert.ToInt32(cmdTurnuva.ExecuteScalar());
                lblTurnuvaSayisi.Text = toplamTurnuva.ToString();

                SqlCommand cmdOdul = new SqlCommand("SELECT ISNULL(COUNT(KazandigiOdul), 0) FROM Uyeler WHERE KazandigiOdul IS NOT NULL", baglanti);
                int toplamOdul = Convert.ToInt32(cmdOdul.ExecuteScalar());
                label4.Text = toplamOdul.ToString();


                // 3. GRAFİĞİ BULMA VE DİNAMİK OLARAK DOLDURMA
                // Formun içindeki Chart nesnesini otomatik buluyoruz (Böylece Name hatası vermez)
                Chart dinamikChart = this.Controls.Find("chart1", true).FirstOrDefault() as Chart;

                if (dinamikChart == null)
                {
                    // Eğer yukarıdaki isimle bulamazsa formdaki ilk bulduğu grafik nesnesini seçer
                    dinamikChart = this.tabPage4.Controls.OfType<Chart>().FirstOrDefault();
                }

                if (dinamikChart != null)
                {
                    dinamikChart.Series["Series1"].Points.Clear(); // Önce temizleyelim

                    // Grafiğe sayısal verileri ekliyoruz
                    dinamikChart.Series["Series1"].Points.AddXY("Turnuva Sayısı", toplamTurnuva);
                    dinamikChart.Series["Series1"].Points.AddXY("Ödül Sayısı", toplamOdul);
                    dinamikChart.Series["Series1"].Points.AddXY("Diğer", 5);

                    // Renklendirme
                    dinamikChart.Series["Series1"].Points[0].Color = Color.DodgerBlue;
                    dinamikChart.Series["Series1"].Points[1].Color = Color.Orange;
                    dinamikChart.Series["Series1"].Points[2].Color = Color.LimeGreen;
                }
                else
                {
                    MessageBox.Show("Grafik nesnesi form üzerinde bulunamadı! Lütfen tasarım ekranını kontrol edin.");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken bir hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }
    }
}