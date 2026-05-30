using System;
using System.Data;
using System.Windows.Forms;
using HakemOtomasyonu.BL;

namespace HakemOtomasyonu.UI
{
    public partial class FrmMaclar : Form
    {
        private readonly MacBL macIslem = new MacBL();
        private readonly TakimBL takimIslem = new TakimBL();
        private DataTable _dt;
        private int? _seciliMacID = null;

        public FrmMaclar()
        {
            InitializeComponent();
        }

        private void FrmMaclar_Load(object sender, EventArgs e)
        {
            TakimlariYukle();
            dtpMacTarihi.Value = DateTime.Now;
            Listele();
        }

        private void TakimlariYukle()
        {
            try
            {
                var takimlar = takimIslem.TakimlariGetir();
                cmbEv.DataSource = takimlar.Copy();
                cmbEv.ValueMember = "TakimID";
                cmbEv.DisplayMember = "TakimAdi";
                cmbEv.SelectedIndex = -1;
                cmbDeplasman.DataSource = takimlar.Copy();
                cmbDeplasman.ValueMember = "TakimID";
                cmbDeplasman.DisplayMember = "TakimAdi";
                cmbDeplasman.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Takım listesi yüklenemedi: " + ex.Message); }
        }

        private void Listele()
        {
            try
            {
                _dt = macIslem.MaclariGetir();
                dgvMaclar.DataSource = _dt;
                FormStilleri.IzgarayiBicimlendir(dgvMaclar);
                if (dgvMaclar.Columns.Contains("Ev ID")) dgvMaclar.Columns["Ev ID"].Visible = false;
                if (dgvMaclar.Columns.Contains("Dep. ID")) dgvMaclar.Columns["Dep. ID"].Visible = false;
                if (dgvMaclar.Columns.Contains("ID")) dgvMaclar.Columns["ID"].FillWeight = 50;
                if (_dt != null) lblKayitSayisi.Text = $"Toplam: {_dt.Rows.Count} kayıt";
                lblDurum.Text = "Maç listesi yenilendi.";
            }
            catch (Exception ex) { MessageBox.Show("Listeleme hatası:\n\n" + ex.Message); }
        }

        private bool Gecerli(out string hata)
        {
            if (cmbEv.SelectedValue == null) { hata = "Ev sahibi takım seçin."; return false; }
            if (cmbDeplasman.SelectedValue == null) { hata = "Deplasman takımı seçin."; return false; }
            if (Convert.ToInt32(cmbEv.SelectedValue) == Convert.ToInt32(cmbDeplasman.SelectedValue))
            { hata = "Ev sahibi ve deplasman takımı aynı olamaz."; return false; }
            if (string.IsNullOrWhiteSpace(txtStadyum.Text)) { hata = "Stadyum gerekli."; return false; }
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
                macIslem.MacEkle(
                    Convert.ToInt32(cmbEv.SelectedValue),
                    Convert.ToInt32(cmbDeplasman.SelectedValue),
                    txtStadyum.Text.Trim(),
                    dtpMacTarihi.Value);
                MessageBox.Show("Maç eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Ekleme hatası:\n\n" + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliMacID == null)
            {
                MessageBox.Show("Önce bir maç seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Gecerli(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                macIslem.MacGuncelle(
                    _seciliMacID.Value,
                    Convert.ToInt32(cmbEv.SelectedValue),
                    Convert.ToInt32(cmbDeplasman.SelectedValue),
                    txtStadyum.Text.Trim(),
                    dtpMacTarihi.Value,
                    string.IsNullOrWhiteSpace(txtSkor.Text) ? null : txtSkor.Text.Trim());
                MessageBox.Show("Maç güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme hatası:\n\n" + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliMacID == null)
            {
                MessageBox.Show("Önce bir maç seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bu maçı silmek istiyor musunuz?\n(İlgili atama ve kart olayları da silinir)",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                macIslem.MacSil(_seciliMacID.Value);
                MessageBox.Show("Maç silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Silme hatası:\n\n" + ex.Message); }
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); Temizle(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void dgvMaclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvMaclar.CurrentRow == null) return;
            try
            {
                var row = dgvMaclar.CurrentRow;
                _seciliMacID = Convert.ToInt32(row.Cells["ID"].Value);
                cmbEv.SelectedValue = Convert.ToInt32(row.Cells["Ev ID"].Value);
                cmbDeplasman.SelectedValue = Convert.ToInt32(row.Cells["Dep. ID"].Value);
                txtStadyum.Text = row.Cells["Stadyum"].Value?.ToString() ?? "";
                if (row.Cells["Tarih"].Value != DBNull.Value)
                    dtpMacTarihi.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
                txtSkor.Text = row.Cells["Skor"].Value?.ToString() ?? "";

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                lblDurum.Text = $"Seçili maç ID: {_seciliMacID}";
            }
            catch (Exception ex) { MessageBox.Show("Veri aktarımında sorun: " + ex.Message); }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (_dt == null) return;
            string f = txtAra.Text.Replace("'", "''");
            try
            {
                _dt.DefaultView.RowFilter =
                    $"[Ev Sahibi] LIKE '%{f}%' OR [Deplasman] LIKE '%{f}%' OR " +
                    $"[Stadyum] LIKE '%{f}%' OR [Skor] LIKE '%{f}%'";
                lblKayitSayisi.Text = $"Toplam: {_dt.DefaultView.Count} kayıt";
            }
            catch { _dt.DefaultView.RowFilter = string.Empty; }
        }

        private void Temizle()
        {
            cmbEv.SelectedIndex = -1;
            cmbDeplasman.SelectedIndex = -1;
            txtStadyum.Clear();
            txtSkor.Clear();
            dtpMacTarihi.Value = DateTime.Now;
            _seciliMacID = null;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            if (dgvMaclar != null) dgvMaclar.ClearSelection();
            cmbEv.Focus();
        }
    }
}
