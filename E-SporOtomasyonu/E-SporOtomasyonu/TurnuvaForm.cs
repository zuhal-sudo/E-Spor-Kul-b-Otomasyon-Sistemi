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
    public partial class TurnuvaForm : Form
    {
        // Verileri hafızada tutmak için DataTable tanımı
        DataTable dtTurnuvalar = new DataTable();
        public TurnuvaForm()
        {
            InitializeComponent();
        }

        private void TurnuvaForm_Load(object sender, EventArgs e)
        {
            {
                // Tablo sütunlarını oluşturma
                dtTurnuvalar.Columns.Add("Turnuva Adı", typeof(string));
                dtTurnuvalar.Columns.Add("Açıklama", typeof(string));

                // DataGridView'e bağlama
                dgvTurnuvaListesi.DataSource = dtTurnuvalar;
                dgvTurnuvaListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Satırın tamamının seçilmesi için (Düzenle ve Sil butonlarının sağlıklı çalışması için)
                dgvTurnuvaListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtTurnuvaAdi.Text) && !string.IsNullOrEmpty(txtAciklama.Text))
            {
                // Yeni satır ekleme
                dtTurnuvalar.Rows.Add(txtTurnuvaAdi.Text.Trim(), txtAciklama.Text.Trim());

                // Alanları temizle
                txtTurnuvaAdi.Clear();
                txtAciklama.Clear();
                txtTurnuvaAdi.Focus();
            }
            else
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvTurnuvaListesi.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvTurnuvaListesi.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dgvTurnuvaListesi.Rows.Remove(row);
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
            if (dgvTurnuvaListesi.SelectedRows.Count > 0)
            {
                DataGridViewRow seciliSatir = dgvTurnuvaListesi.SelectedRows[0];
                bool guncellendiMi = false;

                // Turnuva adı kutusu boş değilse SADECE turnuva adını güncelle
                if (!string.IsNullOrWhiteSpace(txtTurnuvaAdi.Text))
                {
                    seciliSatir.Cells["Turnuva Adı"].Value = txtTurnuvaAdi.Text.Trim();
                    guncellendiMi = true;
                }

                // Açıklama kutusu boş değilse SADECE açıklamayı güncelle
                if (!string.IsNullOrWhiteSpace(txtAciklama.Text))
                {
                    seciliSatir.Cells["Açıklama"].Value = txtAciklama.Text.Trim();
                    guncellendiMi = true;
                }

                if (guncellendiMi)
                {
                    MessageBox.Show("Kayıt başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Güncelleme yapabilmek için en az bir alanı doldurmalısınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz satırı tablodan seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvTurnuvaListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTurnuvaListesi.Rows[e.RowIndex];

                if (row.Cells["Turnuva Adı"].Value != null)
                    txtTurnuvaAdi.Text = row.Cells["Turnuva Adı"].Value.ToString();

                if (row.Cells["Açıklama"].Value != null)
                    txtAciklama.Text = row.Cells["Açıklama"].Value.ToString();
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            DataView dv = dtTurnuvalar.DefaultView;
            List<string> filtreler = new List<string>();

            // 1. Turnuva Adı kutusu doluysa filtre listesine ekle
            if (!string.IsNullOrEmpty(txtTurnuvaAdi.Text))
            {
                filtreler.Add(string.Format("[Turnuva Adı] LIKE '%{0}%'", txtTurnuvaAdi.Text.Trim()));
            }

            // 2. Açıklama kutusu doluysa filtre listesine ekle
            if (!string.IsNullOrEmpty(txtAciklama.Text))
            {
                filtreler.Add(string.Format("[Açıklama] LIKE '%{0}%'", txtAciklama.Text.Trim()));
            }

            // 3. Filtreleri birleştir ve uygula
            if (filtreler.Count > 0)
            {
                // İki kutu da doluysa ikisine birden uyan kayıtları listeler
                dv.RowFilter = string.Join(" AND ", filtreler);
            }
            else
            {
                // Kutular boşsa filtreyi kaldırır, tüm listeyi getirir
                dv.RowFilter = "";
            }

            dgvTurnuvaListesi.DataSource = dv;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            // Kutuları temizle
            txtTurnuvaAdi.Clear();
            txtAciklama.Clear();

            // Filtreyi kaldır ve tüm listeyi yeniden yükle
            DataView dv = dtTurnuvalar.DefaultView;
            dv.RowFilter = "";
            dgvTurnuvaListesi.DataSource = dv;

            MessageBox.Show("Tüm turnuva listesi yenilendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
