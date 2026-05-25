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

namespace E_SporOtomasyonu
{
    public partial class UyeForm : Form
    {
        // Veritabanı bağlantı dizesi
        SqlConnection baglanti = new SqlConnection("Server=.;Database=ESporDB;Trusted_Connection=True;");
        public UyeForm()
        {
            InitializeComponent();
        }

        // 1. LİSTELEME KOMUTU
        void Listele()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Uyeler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                // ID kolonunu kullanıcıdan gizle
                if (dataGridView1.Columns.Count > 0) dataGridView1.Columns[0].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void UyeForm_Load(object sender, EventArgs e) => Listele();

        // 2. EKLEME (KAYDET) KOMUTU
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUyeAd.Text)) { MessageBox.Show("Üye adı boş olamaz!"); return; }

                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO Uyeler (UyeAd, Antrenor, Oyun, Saat, Turnuva, Odul, Puan) VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7)", baglanti);

                komut.Parameters.AddWithValue("@p1", txtUyeAd.Text);
                komut.Parameters.AddWithValue("@p2", cmbAntrenor.Text);
                komut.Parameters.AddWithValue("@p3", cmbOyun.Text); // Veya cmbOyun.Text
                komut.Parameters.AddWithValue("@p4", cmbSaat.Text); // Veya cmbSaat.Text
                komut.Parameters.AddWithValue("@p5", txtTurnuva.Text);
                komut.Parameters.AddWithValue("@p6", txtOdul.Text);

                int puan;
                int.TryParse(txtPuan.Text, out puan);
                komut.Parameters.AddWithValue("@p7", puan);

                komut.ExecuteNonQuery();
                MessageBox.Show("Üye başarıyla kaydedildi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            finally { baglanti.Close(); Listele(); Temizle(); }
        }

        // 3. SİLME KOMUTU
        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null) return;

                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM Uyeler WHERE Id=@id", baglanti);
                komut.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells[0].Value);
                komut.ExecuteNonQuery();
                MessageBox.Show("Üye kaydı silindi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            finally { baglanti.Close(); Listele(); }
        }

        // 4. GÜNCELLEME KOMUTU
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null) return;

                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "UPDATE Uyeler SET UyeAd=@p1, Antrenor=@p2, Oyun=@p3, Saat=@p4, Turnuva=@p5, Odul=@p6, Puan=@p7 WHERE Id=@id", baglanti);

                komut.Parameters.AddWithValue("@p1", txtUyeAd.Text);
                komut.Parameters.AddWithValue("@p2", cmbAntrenor.Text);
                komut.Parameters.AddWithValue("@p3", cmbOyun.Text);
                komut.Parameters.AddWithValue("@p4", cmbSaat.Text);
                komut.Parameters.AddWithValue("@p5", txtTurnuva.Text);
                komut.Parameters.AddWithValue("@p6", txtOdul.Text);

                int puan;
                int.TryParse(txtPuan.Text, out puan);
                komut.Parameters.AddWithValue("@p7", puan);
                komut.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells[0].Value);

                komut.ExecuteNonQuery();
                MessageBox.Show("Bilgiler güncellendi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            finally { baglanti.Close(); Listele(); }
        }

        // 5. ARAMA KOMUTU
        private void btnAra_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Uyeler WHERE UyeAd LIKE @ara", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@ara", "%" + txtAra.Text + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }



        // DÜZELTME: CellContentClick yerine CellClick kullanıldı (daha kararlı çalışır)
        // Grid'den tıklanan veriyi kutulara çekme
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtUyeAd.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                cmbAntrenor.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                // Diğer hücreleri sırasıyla buraya doldurabilirsin
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => Temizle();

        void Temizle()
        {
            txtUyeAd.Clear();
            txtTurnuva.Clear();
            txtOdul.Clear();
            txtPuan.Clear();
            cmbAntrenor.SelectedIndex = -1;
            // Diğer kutuları da buraya ekleyebilirsin
            txtUyeAd.Focus();
        }

    }
}
