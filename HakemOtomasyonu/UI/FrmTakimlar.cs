using System;
using System.Data;
using System.Windows.Forms;
using HakemOtomasyonu.BL;

namespace HakemOtomasyonu.UI
{
    public partial class FrmTakimlar : Form
    {
        private readonly TakimBL takimIslem = new TakimBL();
        private DataTable _dt;
        private int? _seciliTakimID = null;

        public FrmTakimlar()
        {
            InitializeComponent();
        }

        private void FrmTakimlar_Load(object sender, EventArgs e)
        {
            cmbLigKategorisi.SelectedIndex = -1;
            Listele();
        }

        private void Listele()
        {
            try
            {
                _dt = takimIslem.TakimlariGetir();
                dgvTakimlar.DataSource = _dt;
                FormStilleri.IzgarayiBicimlendir(dgvTakimlar);
                if (_dt != null) lblKayitSayisi.Text = $"Toplam: {_dt.Rows.Count} kayıt";
                lblDurum.Text = "Takım listesi yenilendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler listelenirken bir hata oluştu:\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool Gecerli(out string hata)
        {
            if (string.IsNullOrWhiteSpace(txtTakimAdi.Text)) { hata = "Takım adı gerekli."; return false; }
            if (!int.TryParse(txtKurulusYili.Text, out int yil) || yil < 1850 || yil > DateTime.Now.Year + 1)
            { hata = "Geçerli bir kuruluş yılı girin."; return false; }
            if (string.IsNullOrWhiteSpace(txtSehir.Text)) { hata = "Şehir gerekli."; return false; }
            if (cmbLigKategorisi.SelectedIndex < 0) { hata = "Lig kategorisi seçin."; return false; }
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
                int.TryParse(txtKurulusYili.Text, out int yil);
                takimIslem.TakimEkle(txtTakimAdi.Text.Trim(), yil, txtSehir.Text.Trim(), cmbLigKategorisi.SelectedItem.ToString());
                MessageBox.Show("Takım eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliTakimID == null)
            {
                MessageBox.Show("Lütfen önce tablodan bir takım seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Gecerli(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int.TryParse(txtKurulusYili.Text, out int yil);
                takimIslem.TakimGuncelle(_seciliTakimID.Value, txtTakimAdi.Text.Trim(), yil,
                    txtSehir.Text.Trim(), cmbLigKategorisi.SelectedItem.ToString());
                MessageBox.Show("Takım güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliTakimID == null)
            {
                MessageBox.Show("Lütfen silmek için bir takım seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"\"{txtTakimAdi.Text}\" takımını silmek istediğinize emin misiniz?\n(Bağlı futbolcular ve maçlar da etkilenebilir)",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                takimIslem.TakimSil(_seciliTakimID.Value);
                MessageBox.Show("Takım silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); Temizle(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void dgvTakimlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTakimlar.CurrentRow == null) return;
            var row = dgvTakimlar.CurrentRow;
            try
            {
                _seciliTakimID = Convert.ToInt32(row.Cells["TakimID"].Value);
                txtTakimAdi.Text = row.Cells["TakimAdi"].Value?.ToString() ?? "";
                txtKurulusYili.Text = row.Cells["KurulusYili"].Value?.ToString() ?? "";
                txtSehir.Text = row.Cells["Sehir"].Value?.ToString() ?? "";
                string lig = row.Cells["LigKategorisi"].Value?.ToString() ?? "";
                int idx = cmbLigKategorisi.Items.IndexOf(lig);
                if (idx >= 0) cmbLigKategorisi.SelectedIndex = idx;
                else if (!string.IsNullOrEmpty(lig))
                {
                    cmbLigKategorisi.Items.Add(lig);
                    cmbLigKategorisi.SelectedIndex = cmbLigKategorisi.Items.Count - 1;
                }

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                lblDurum.Text = $"Seçili takım: {txtTakimAdi.Text}";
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
                    $"CONVERT(TakimID,'System.String') LIKE '%{f}%' OR " +
                    $"TakimAdi LIKE '%{f}%' OR Sehir LIKE '%{f}%' OR LigKategorisi LIKE '%{f}%'";
                lblKayitSayisi.Text = $"Toplam: {_dt.DefaultView.Count} kayıt";
            }
            catch { _dt.DefaultView.RowFilter = string.Empty; }
        }

        private void Temizle()
        {
            txtTakimAdi.Clear();
            txtKurulusYili.Clear();
            txtSehir.Clear();
            cmbLigKategorisi.SelectedIndex = -1;
            _seciliTakimID = null;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            if (dgvTakimlar != null) dgvTakimlar.ClearSelection();
            txtTakimAdi.Focus();
        }
    }
}
