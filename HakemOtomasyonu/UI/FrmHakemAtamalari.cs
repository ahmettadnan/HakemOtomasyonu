using System;
using System.Data;
using System.Windows.Forms;
using HakemOtomasyonu.BL;

namespace HakemOtomasyonu.UI
{
    public partial class FrmHakemAtamalari : Form
    {
        private readonly HakemAtamasiBL atamaIslem = new HakemAtamasiBL();
        private readonly HakemBL hakemIslem = new HakemBL();
        private readonly MacBL macIslem = new MacBL();
        private DataTable _dt;
        private int? _seciliAtamaID = null;

        public FrmHakemAtamalari()
        {
            InitializeComponent();
        }

        private void FrmHakemAtamalari_Load(object sender, EventArgs e)
        {
            HakemleriYukle();
            MaclariYukle();
            cmbGorev.SelectedIndex = -1;
            Listele();
        }

        private void HakemleriYukle()
        {
            try
            {
                var hakemler = hakemIslem.HakemleriGetir();
                // Görsel ad: "Ad Soyad (Klasman)" formatında bir hesaplanmış kolon ekle
                var dt = hakemler.Copy();
                if (!dt.Columns.Contains("Goruntu"))
                {
                    var col = new DataColumn("Goruntu", typeof(string), "[Adı] + ' ' + [Soyadı] + ' (' + [Klasman] + ')'");
                    dt.Columns.Add(col);
                }
                cmbHakem.DataSource = dt;
                cmbHakem.ValueMember = "ID";
                cmbHakem.DisplayMember = "Goruntu";
                cmbHakem.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Hakem listesi yüklenemedi: " + ex.Message); }
        }

        private void MaclariYukle()
        {
            try
            {
                var dt = macIslem.MaclariGetir();
                if (!dt.Columns.Contains("Goruntu"))
                {
                    var col = new DataColumn("Goruntu", typeof(string),
                        "CONVERT([ID],'System.String') + ' - ' + [Ev Sahibi] + ' vs ' + [Deplasman]");
                    dt.Columns.Add(col);
                }
                cmbMac.DataSource = dt;
                cmbMac.ValueMember = "ID";
                cmbMac.DisplayMember = "Goruntu";
                cmbMac.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Maç listesi yüklenemedi: " + ex.Message); }
        }

        private void Listele()
        {
            try
            {
                _dt = atamaIslem.AtamalariGetir();
                dgvAtamalar.DataSource = _dt;
                FormStilleri.IzgarayiBicimlendir(dgvAtamalar);
                if (dgvAtamalar.Columns.Contains("Maç ID")) dgvAtamalar.Columns["Maç ID"].Visible = false;
                if (dgvAtamalar.Columns.Contains("Hakem ID")) dgvAtamalar.Columns["Hakem ID"].Visible = false;
                if (dgvAtamalar.Columns.Contains("ID")) dgvAtamalar.Columns["ID"].FillWeight = 50;
                if (dgvAtamalar.Columns.Contains("Net Ücret"))
                {
                    dgvAtamalar.Columns["Net Ücret"].DefaultCellStyle.Format = "N2";
                    dgvAtamalar.Columns["Net Ücret"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (_dt != null) lblKayitSayisi.Text = $"Toplam: {_dt.Rows.Count} atama";
                lblDurum.Text = "Atama listesi yenilendi.";
            }
            catch (Exception ex) { MessageBox.Show("Listeleme hatası:\n\n" + ex.Message); }
        }

        private bool Gecerli(out string hata)
        {
            if (cmbMac.SelectedValue == null) { hata = "Maç seçin."; return false; }
            if (cmbHakem.SelectedValue == null) { hata = "Hakem seçin."; return false; }
            if (cmbGorev.SelectedIndex < 0) { hata = "Görev seçin."; return false; }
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
                atamaIslem.AtamaEkle(
                    Convert.ToInt32(cmbMac.SelectedValue),
                    Convert.ToInt32(cmbHakem.SelectedValue),
                    cmbGorev.SelectedItem.ToString());
                MessageBox.Show("Atama eklendi.\n\n(Lisansı Aktif olmayan hakemler için trigger devreye girer.)",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası:\n\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliAtamaID == null)
            {
                MessageBox.Show("Önce bir atama seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Gecerli(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(numPerformans.Value.ToString(), out int puan)) puan = 0;
            try
            {
                atamaIslem.AtamaGuncelle(
                    _seciliAtamaID.Value,
                    Convert.ToInt32(cmbMac.SelectedValue),
                    Convert.ToInt32(cmbHakem.SelectedValue),
                    cmbGorev.SelectedItem.ToString(),
                    puan);
                MessageBox.Show("Atama güncellendi.\n\nNet ücret fn_MaasHesapla fonksiyonu ile yeniden hesaplanır.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme hatası:\n\n" + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliAtamaID == null)
            {
                MessageBox.Show("Önce bir atama seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bu atamayı silmek istiyor musunuz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                atamaIslem.AtamaSil(_seciliAtamaID.Value);
                MessageBox.Show("Atama silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Silme hatası:\n\n" + ex.Message); }
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); Temizle(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void dgvAtamalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvAtamalar.CurrentRow == null) return;
            try
            {
                var row = dgvAtamalar.CurrentRow;
                _seciliAtamaID = Convert.ToInt32(row.Cells["ID"].Value);
                cmbMac.SelectedValue = Convert.ToInt32(row.Cells["Maç ID"].Value);
                cmbHakem.SelectedValue = Convert.ToInt32(row.Cells["Hakem ID"].Value);
                string gorev = row.Cells["Görev"].Value?.ToString() ?? "";
                int idx = cmbGorev.Items.IndexOf(gorev);
                if (idx >= 0) cmbGorev.SelectedIndex = idx;
                else if (!string.IsNullOrEmpty(gorev))
                { cmbGorev.Items.Add(gorev); cmbGorev.SelectedIndex = cmbGorev.Items.Count - 1; }

                if (row.Cells["Performans"].Value != DBNull.Value)
                {
                    int p = Convert.ToInt32(row.Cells["Performans"].Value);
                    numPerformans.Value = Math.Max(0, Math.Min(100, p));
                }

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                lblDurum.Text = $"Seçili atama ID: {_seciliAtamaID}";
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
                    $"[Hakem] LIKE '%{f}%' OR [Maç] LIKE '%{f}%' OR [Görev] LIKE '%{f}%'";
                lblKayitSayisi.Text = $"Toplam: {_dt.DefaultView.Count} atama";
            }
            catch { _dt.DefaultView.RowFilter = string.Empty; }
        }

        private void Temizle()
        {
            cmbMac.SelectedIndex = -1;
            cmbHakem.SelectedIndex = -1;
            cmbGorev.SelectedIndex = -1;
            numPerformans.Value = 0;
            _seciliAtamaID = null;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            if (dgvAtamalar != null) dgvAtamalar.ClearSelection();
            cmbMac.Focus();
        }
    }
}
