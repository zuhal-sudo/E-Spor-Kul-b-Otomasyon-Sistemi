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
    public partial class ÖdülTakibiForm : Form
    {
        // Verileri hafızada tutmak için DataTable
        DataTable dtOduller = new DataTable();
        public ÖdülTakibiForm()
        {
            InitializeComponent();
        }

        private void ÖdülTakibiForm_Load(object sender, EventArgs e)
        {
            // Tablo sütunlarını oluştur
            dtOduller.Columns.Add("Ödül Adı", typeof(string));
            dtOduller.Columns.Add("Açıklama", typeof(string));

            // DataGridView'e bağla
            dgvOdulListesi.DataSource = dtOduller;
            dgvOdulListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Satır seçme modu
            dgvOdulListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOdulAdi.Text) &&
                !string.IsNullOrEmpty(txtAciklama.Text))
            {
                // Yeni kayıt ekle
                dtOduller.Rows.Add(
                    txtOdulAdi.Text.Trim(),
                    txtAciklama.Text.Trim()
                );

                // Kutuları temizle
                txtOdulAdi.Clear();
                txtAciklama.Clear();
                txtOdulAdi.Focus();
            }
            else
            {
                MessageBox.Show(
                    "Lütfen tüm alanları doldurun!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvOdulListesi.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvOdulListesi.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        dgvOdulListesi.Rows.Remove(row);
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    "Lütfen silmek istediğiniz satırı seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOdulListesi.SelectedRows.Count > 0)
            {
                DataGridViewRow seciliSatir =
                    dgvOdulListesi.SelectedRows[0];

                bool guncellendiMi = false;

                // Ödül Adı güncelle
                if (!string.IsNullOrWhiteSpace(txtOdulAdi.Text))
                {
                    seciliSatir.Cells["Ödül Adı"].Value =
                        txtOdulAdi.Text.Trim();

                    guncellendiMi = true;
                }

                // Açıklama güncelle
                if (!string.IsNullOrWhiteSpace(txtAciklama.Text))
                {
                    seciliSatir.Cells["Açıklama"].Value =
                        txtAciklama.Text.Trim();

                    guncellendiMi = true;
                }

                if (guncellendiMi)
                {
                    MessageBox.Show(
                        "Kayıt başarıyla güncellendi.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Güncellemek için en az bir alan doldurun!",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            else
            {
                MessageBox.Show(
                    "Lütfen düzenlemek istediğiniz satırı seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            DataView dv = dtOduller.DefaultView;

            List<string> filtreler = new List<string>();

            // Ödül adı filtresi
            if (!string.IsNullOrEmpty(txtOdulAdi.Text))
            {
                filtreler.Add(
                    string.Format(
                        "[Ödül Adı] LIKE '%{0}%'",
                        txtOdulAdi.Text.Trim()
                    )
                );
            }

            // Açıklama filtresi
            if (!string.IsNullOrEmpty(txtAciklama.Text))
            {
                filtreler.Add(
                    string.Format(
                        "[Açıklama] LIKE '%{0}%'",
                        txtAciklama.Text.Trim()
                    )
                );
            }

            // Filtre uygula
            if (filtreler.Count > 0)
            {
                dv.RowFilter = string.Join(" AND ", filtreler);
            }
            else
            {
                dv.RowFilter = "";
            }

            dgvOdulListesi.DataSource = dv;
        }

        private void dgvOdulListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvOdulListesi.Rows[e.RowIndex];

                if (row.Cells["Ödül Adı"].Value != null)
                {
                    txtOdulAdi.Text =
                        row.Cells["Ödül Adı"].Value.ToString();
                }

                if (row.Cells["Açıklama"].Value != null)
                {
                    txtAciklama.Text =
                        row.Cells["Açıklama"].Value.ToString();
                }
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            // Kutuları temizle
            txtOdulAdi.Clear();
            txtAciklama.Clear();

            // Filtreyi kaldır
            DataView dv = dtOduller.DefaultView;
            dv.RowFilter = "";

            dgvOdulListesi.DataSource = dv;

            MessageBox.Show(
                "Tüm ödül listesi yenilendi.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
    