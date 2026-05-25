using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace E_SporOtomasyonu
{
    public partial class AntrenorForm : Form
    {
        // Verileri tutacak tablo yapısı
        DataTable dtAntrenorler = new DataTable();

        public AntrenorForm()
        {
            InitializeComponent();
        }

        private void AntrenorForm_Load_1(object sender, EventArgs e)
        {
            // Sütunları oluştur
            dtAntrenorler.Columns.Add("Antrenör Adı", typeof(string));
            dtAntrenorler.Columns.Add("Uzmanlık", typeof(string));

            // Tabloyu ekrana bağla
            dgvAntrenorListesi.DataSource = dtAntrenorler;
            dgvAntrenorListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAntrenorListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtAntrenorAdi.Text) && !string.IsNullOrWhiteSpace(txtUzmanlik.Text))
            {
                dtAntrenorler.Rows.Add(txtAntrenorAdi.Text.Trim(), txtUzmanlik.Text.Trim());
                txtAntrenorAdi.Clear();
                txtUzmanlik.Text = ""; // Veya Clear()
            }
            else
            {
                MessageBox.Show("Lütfen tüm bilgileri giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvAntrenorListesi.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvAntrenorListesi.SelectedRows)
                {
                    if (!row.IsNewRow) dgvAntrenorListesi.Rows.Remove(row);
                }
            }
            else
            {
                MessageBox.Show("Silinecek antrenörü seçiniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvAntrenorListesi.SelectedRows.Count > 0)
            {
                DataGridViewRow seciliSatir = dgvAntrenorListesi.SelectedRows[0];
                bool guncellendiMi = false;

                if (!string.IsNullOrWhiteSpace(txtAntrenorAdi.Text))
                {
                    seciliSatir.Cells["Antrenör Adı"].Value = txtAntrenorAdi.Text.Trim();
                    guncellendiMi = true;
                }

                if (!string.IsNullOrWhiteSpace(txtUzmanlik.Text))
                {
                    seciliSatir.Cells["Uzmanlık"].Value = txtUzmanlik.Text.Trim();
                    guncellendiMi = true;
                }

                if (guncellendiMi) MessageBox.Show("Kayıt güncellendi.");
            }
            else
            {
                MessageBox.Show("Düzenlemek için satır seçiniz!");
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            DataView dv = dtAntrenorler.DefaultView;
            List<string> filtreler = new List<string>();

            if (!string.IsNullOrEmpty(txtAntrenorAdi.Text))
                filtreler.Add(string.Format("[Antrenör Adı] LIKE '%{0}%'", txtAntrenorAdi.Text.Trim()));

            if (!string.IsNullOrEmpty(txtUzmanlik.Text))
                filtreler.Add(string.Format("[Uzmanlık] LIKE '%{0}%'", txtUzmanlik.Text.Trim()));

            if (filtreler.Count > 0)
                dv.RowFilter = string.Join(" OR ", filtreler); // Herhangi biri uyuyorsa getir
            else
                dv.RowFilter = "";

            dgvAntrenorListesi.DataSource = dv;
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtAntrenorAdi.Clear();
            txtUzmanlik.Text = "";

            DataView dv = dtAntrenorler.DefaultView;
            dv.RowFilter = ""; // Filtreyi kaldır
            dgvAntrenorListesi.DataSource = dv;
        }

        private void dgvAntrenorListesi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAntrenorListesi.Rows[e.RowIndex];
                txtAntrenorAdi.Text = row.Cells["Antrenör Adı"].Value.ToString();
                txtUzmanlik.Text = row.Cells["Uzmanlık"].Value.ToString();
            }
        }
    }
    }
