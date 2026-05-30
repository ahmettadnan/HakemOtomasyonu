using System;
using System.Data;
using System.Windows.Forms;
using HakemOtomasyonu.BL;

namespace HakemOtomasyonu.UI
{
    public partial class FrmFutbolcular : Form
    {
        private readonly FutbolcuBL futbolcuIslem = new FutbolcuBL();
        private readonly TakimBL takimIslem = new TakimBL();
        private DataTable _dt;
        private int? _seciliFutbolcuID = null;

        public FrmFutbolcular()
        {
            InitializeComponent();
        }

        private void FrmFutbolcular_Load(object sender, EventArgs e)
        {
            TakimlariYukle();
            cmbMevki.SelectedIndex = -1;
            cmbCezaDurumu.SelectedIndex = 0;
            Listele();
        }

        private void TakimlariYukle()
        {
            try
            {
                cmbTakim.DataSource = takimIslem.TakimlariGetir();
                cmbTakim.ValueMember = "TakimID";
                cmbTakim.DisplayMember = "TakimAdi";
                cmbTakim.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takım listesi yüklenemedi: " + ex.Message);
            }
        }

        private void Listele()
        {
            try
            {
                _dt = futbolcuIslem.FutbolculariGetir();
                dgvFutbolcular.DataSource = _dt;
                FormStilleri.IzgarayiBicimlendir(dgvFutbolcular);
                if (dgvFutbolcular.Columns.Contains("TakimID")) dgvFutbolcular.Columns["TakimID"].Visible = false;
                if (dgvFutbolcular.Columns.Contains("ID")) dgvFutbolcular.Columns["ID"].FillWeight = 50;
                if (dgvFutbolcular.Columns.Contains("Forma No")) dgvFutbolcular.Columns["Forma No"].FillWeight = 60;
                if (_dt != null) lblKayitSayisi.Text = $"Toplam: {_dt.Rows.Count} kayıt";
                lblDurum.Text = "Futbolcu listesi yenilendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool Gecerli(out string hata)
        {
            if (cmbTakim.SelectedValue == null) { hata = "Takım seçin."; return false; }
            if (string.IsNullOrWhiteSpace(txtAd.Text)) { hata = "Ad gerekli."; return false; }
            if (string.IsNullOrWhiteSpace(txtSoyad.Text)) { hata = "Soyad gerekli."; return false; }
            if (cmbMevki.SelectedIndex < 0) { hata = "Mevki seçin."; return false; }
            if (!int.TryParse(txtFormaNo.Text, out int fno) || fno < 1 || fno > 99)
            { hata = "Forma numarası 1-99 arasında olmalı."; return false; }
            hata = string.Empty;
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!Gecerli(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int.TryParse(txtFormaNo.Text, out int fno);
                futbolcuIslem.FutbolcuEkle(
                    Convert.ToInt32(cmbTakim.SelectedValue),
                    txtAd.Text.Trim(), txtSoyad.Text.Trim(),
                    cmbMevki.SelectedItem.ToString(), fno);
                MessageBox.Show("Futbolcu eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliFutbolcuID == null)
            {
                MessageBox.Show("Önce bir futbolcu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Gecerli(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int.TryParse(txtFormaNo.Text, out int fno);
                futbolcuIslem.FutbolcuGuncelle(
                    _seciliFutbolcuID.Value,
                    Convert.ToInt32(cmbTakim.SelectedValue),
                    txtAd.Text.Trim(), txtSoyad.Text.Trim(),
                    cmbMevki.SelectedItem.ToString(), fno,
                    cmbCezaDurumu.SelectedItem?.ToString() ?? "Yok");
                MessageBox.Show("Futbolcu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliFutbolcuID == null)
            {
                MessageBox.Show("Önce bir futbolcu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"\"{txtAd.Text} {txtSoyad.Text}\" futbolcusunu silmek istiyor musunuz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                futbolcuIslem.FutbolcuSil(_seciliFutbolcuID.Value);
                MessageBox.Show("Futbolcu silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); Temizle(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void dgvFutbolcular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvFutbolcular.CurrentRow == null) return;
            try
            {
                var row = dgvFutbolcular.CurrentRow;
                _seciliFutbolcuID = Convert.ToInt32(row.Cells["ID"].Value);
                cmbTakim.SelectedValue = Convert.ToInt32(row.Cells["TakimID"].Value);
                txtAd.Text = row.Cells["Adı"].Value?.ToString() ?? "";
                txtSoyad.Text = row.Cells["Soyadı"].Value?.ToString() ?? "";
                txtFormaNo.Text = row.Cells["Forma No"].Value?.ToString() ?? "";

                string mevki = row.Cells["Mevki"].Value?.ToString() ?? "";
                int idx = cmbMevki.Items.IndexOf(mevki);
                if (idx >= 0) cmbMevki.SelectedIndex = idx;
                else if (!string.IsNullOrEmpty(mevki))
                { cmbMevki.Items.Add(mevki); cmbMevki.SelectedIndex = cmbMevki.Items.Count - 1; }

                string ceza = row.Cells["Ceza Durumu"].Value?.ToString() ?? "Yok";
                int idx2 = cmbCezaDurumu.Items.IndexOf(ceza);
                cmbCezaDurumu.SelectedIndex = idx2 >= 0 ? idx2 : 0;

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                lblDurum.Text = $"Seçili futbolcu: {txtAd.Text} {txtSoyad.Text}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri aktarımında sorun: " + ex.Message);
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (_dt == null) return;
            string f = txtAra.Text.Replace("'", "''");
            try
            {
                _dt.DefaultView.RowFilter =
                    $"CONVERT([ID],'System.String') LIKE '%{f}%' OR " +
                    $"[Adı] LIKE '%{f}%' OR [Soyadı] LIKE '%{f}%' OR " +
                    $"[Takım] LIKE '%{f}%' OR [Mevki] LIKE '%{f}%' OR [Ceza Durumu] LIKE '%{f}%'";
                lblKayitSayisi.Text = $"Toplam: {_dt.DefaultView.Count} kayıt";
            }
            catch { _dt.DefaultView.RowFilter = string.Empty; }
        }

        private void Temizle()
        {
            txtAd.Clear(); txtSoyad.Clear(); txtFormaNo.Clear();
            cmbTakim.SelectedIndex = -1;
            cmbMevki.SelectedIndex = -1;
            cmbCezaDurumu.SelectedIndex = 0;
            _seciliFutbolcuID = null;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            if (dgvFutbolcular != null) dgvFutbolcular.ClearSelection();
            txtAd.Focus();
        }
    }
}
