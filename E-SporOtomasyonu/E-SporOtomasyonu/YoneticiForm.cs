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
    public partial class YoneticiForm : Form
    {
        // Verileri hafızada tutmak için DataTable tanımı
        DataTable dtYoneticiler = new DataTable();
        public YoneticiForm()
        {
            InitializeComponent();
        }

        private void YoneticiForm_Load(object sender, EventArgs e)
        {
            {
                // Tablo sütunlarını oluşturma
                dtYoneticiler.Columns.Add("Yönetici Adı", typeof(string));
                dtYoneticiler.Columns.Add("Pozisyon", typeof(string));

                // DataGridView'e bağlama
                dgvYoneticiListesi.DataSource = dtYoneticiler;
                dgvYoneticiListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtYoneticiAdi.Text) && !string.IsNullOrEmpty(txtPozisyon.Text))
            {
                // Yeni satır ekleme
                dtYoneticiler.Rows.Add(txtYoneticiAdi.Text, txtPozisyon.Text);

                // Alanları temizle
                txtYoneticiAdi.Clear();
                txtPozisyon.Clear();
                txtYoneticiAdi.Focus();
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvYoneticiListesi.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvYoneticiListesi.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dgvYoneticiListesi.Rows.Remove(row);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz satırı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // 1. Adım: Tablodan bir satır seçilmiş mi kontrol et
            if (dgvYoneticiListesi.SelectedRows.Count > 0)
            {
                DataGridViewRow seciliSatir = dgvYoneticiListesi.SelectedRows[0];
                bool guncellendiMi = false;

                // 2. Adım: Yönetici adı kutusu boş değilse SADECE adı güncelle
                if (!string.IsNullOrWhiteSpace(txtYoneticiAdi.Text))
                {
                    seciliSatir.Cells["Yönetici Adı"].Value = txtYoneticiAdi.Text.Trim();
                    guncellendiMi = true;
                }

                // 3. Adım: Pozisyon kutusu boş değilse SADECE pozisyonu güncelle
                if (!string.IsNullOrWhiteSpace(txtPozisyon.Text))
                {
                    seciliSatir.Cells["Pozisyon"].Value = txtPozisyon.Text.Trim();
                    guncellendiMi = true;
                }

                // 4. Adım: En az bir alan güncellendiyse onay mesajı göster
                if (guncellendiMi)
                {
                    MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // İsteğe bağlı: Güncelleme sonrası kutuları temizlemek isterseniz alt satırları aktif edebilirsiniz
                    // txtYoneticiAdi.Clear();
                    // txtPozisyon.Clear();
                }
                else
                {
                    // İki kutu birden tamamen temizlenip butona basıldıysa çalışır
                    MessageBox.Show("Güncelleme yapabilmek için en az bir alanı doldurmalısınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                // Tablodan seçim yapılmadıysa bu uyarı çalışır
                MessageBox.Show("Lütfen düzenlemek istediğiniz satırı tablodan seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Tablodan bir satıra tıklandığında verileri otomatik yukarıdaki kutulara çekmek için:
        private void dgvYoneticiListesi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklanmadıysa ve geçerli bir satırsa verileri çek
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvYoneticiListesi.Rows[e.RowIndex];

                // Hücre değerleri null (boş) değilse kutulara aktar
                if (row.Cells["Yönetici Adı"].Value != null)
                    txtYoneticiAdi.Text = row.Cells["Yönetici Adı"].Value.ToString();

                if (row.Cells["Pozisyon"].Value != null)
                    txtPozisyon.Text = row.Cells["Pozisyon"].Value.ToString();
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            DataView dv = dtYoneticiler.DefaultView;
            List<string> filtreler = new List<string>();

            // 1. Yönetici Adı kutusunda veri varsa filtreye ekle
            if (!string.IsNullOrEmpty(txtYoneticiAdi.Text))
            {
                filtreler.Add(string.Format("[Yönetici Adı] LIKE '%{0}%'", txtYoneticiAdi.Text.Trim()));
            }

            // 2. Pozisyon kutusunda veri varsa filtreye ekle
            if (!string.IsNullOrEmpty(txtPozisyon.Text)) // Veya yeni eklediğiniz txtAraPozisyon.Text
            {
                filtreler.Add(string.Format("[Pozisyon] LIKE '%{0}%'", txtPozisyon.Text.Trim()));
            }

            // 3. Filtreleri birleştir ve uygula
            if (filtreler.Count > 0)
            {
                // İki kutu da doluysa ikisine de uyanları getirir (AND mantığı)
                dv.RowFilter = string.Join(" AND ", filtreler);
            }
            else
            {
                // İki kutu da boşsa tüm listeyi geri getirir
                dv.RowFilter = "";
            }

            dgvYoneticiListesi.DataSource = dv;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {// 1. Üstteki metin kutularını (Text kısımlarını) tamamen temizler
            txtYoneticiAdi.Clear();
            txtPozisyon.Clear();

            // 2. Tablo üzerindeki tüm filtreleri kaldırır ve orijinal listeyi geri yükler
            DataView dv = dtYoneticiler.DefaultView;
            dv.RowFilter = "";
            dgvYoneticiListesi.DataSource = dv;

            // 3. Kullanıcıya işlemin başarılı olduğunu bildirir
            MessageBox.Show("Tüm yönetici listesi yenilendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
