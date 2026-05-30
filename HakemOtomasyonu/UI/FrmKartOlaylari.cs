using System;
using System.Data;
using System.Windows.Forms;
using HakemOtomasyonu.BL;

namespace HakemOtomasyonu.UI
{
    public partial class FrmKartOlaylari : Form
    {
        private readonly KartOlayiBL kartIslem = new KartOlayiBL();
        private readonly FutbolcuBL futbolcuIslem = new FutbolcuBL();
        private readonly MacBL macIslem = new MacBL();
        private DataTable _dt;
        private int? _seciliOlayID = null;

        public FrmKartOlaylari()
        {
            InitializeComponent();
        }

        private void FrmKartOlaylari_Load(object sender, EventArgs e)
        {
            FutbolcularYukle();
            MaclariYukle();
            cmbKartTuru.SelectedIndex = -1;
            Listele();
        }

        private void FutbolcularYukle()
        {
            try
            {
                var dt = futbolcuIslem.FutbolculariGetir();
                if (!dt.Columns.Contains("Goruntu"))
                {
                    var col = new DataColumn("Goruntu", typeof(string),
                        "[Adı] + ' ' + [Soyadı] + ' (' + [Takım] + ')'");
                    dt.Columns.Add(col);
                }
                cmbFutbolcu.DataSource = dt;
                cmbFutbolcu.ValueMember = "ID";
                cmbFutbolcu.DisplayMember = "Goruntu";
                cmbFutbolcu.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Futbolcu listesi yüklenemedi: " + ex.Message); }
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
                _dt = kartIslem.KartOlaylariniGetir();
                dgvKartlar.DataSource = _dt;
                FormStilleri.IzgarayiBicimlendir(dgvKartlar);
                if (dgvKartlar.Columns.Contains("Maç ID")) dgvKartlar.Columns["Maç ID"].Visible = false;
                if (dgvKartlar.Columns.Contains("Futbolcu ID")) dgvKartlar.Columns["Futbolcu ID"].Visible = false;
                if (dgvKartlar.Columns.Contains("ID")) dgvKartlar.Columns["ID"].FillWeight = 50;
                if (dgvKartlar.Columns.Contains("Dakika")) dgvKartlar.Columns["Dakika"].FillWeight = 60;
                if (_dt != null) lblKayitSayisi.Text = $"Toplam: {_dt.Rows.Count} kart olayı";
                lblDurum.Text = "Kart olayı listesi yenilendi.";
            }
            catch (Exception ex) { MessageBox.Show("Listeleme hatası:\n\n" + ex.Message); }
        }

        private bool Gecerli(out string hata)
        {
            if (cmbMac.SelectedValue == null) { hata = "Maç seçin."; return false; }
            if (cmbFutbolcu.SelectedValue == null) { hata = "Futbolcu seçin."; return false; }
            if (cmbKartTuru.SelectedIndex < 0) { hata = "Kart türü seçin."; return false; }
            if (numDakika.Value < 1 || numDakika.Value > 130) { hata = "Dakika 1-130 arası olmalı."; return false; }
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
                kartIslem.KartOlayiEkle(
                    Convert.ToInt32(cmbMac.SelectedValue),
                    Convert.ToInt32(cmbFutbolcu.SelectedValue),
                    cmbKartTuru.SelectedItem.ToString(),
                    (int)numDakika.Value,
                    txtAciklama.Text.Trim());
                MessageBox.Show("Kart olayı eklendi.\n\n(Kırmızı kart için trg_KirmiziKartCeza tetikleyicisi futbolcuyu cezalı yapar.)",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Ekleme hatası:\n\n" + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliOlayID == null)
            {
                MessageBox.Show("Önce bir kart olayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Gecerli(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                kartIslem.KartOlayiGuncelle(
                    _seciliOlayID.Value,
                    Convert.ToInt32(cmbMac.SelectedValue),
                    Convert.ToInt32(cmbFutbolcu.SelectedValue),
                    cmbKartTuru.SelectedItem.ToString(),
                    (int)numDakika.Value,
                    txtAciklama.Text.Trim());
                MessageBox.Show("Kart olayı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Güncelleme hatası:\n\n" + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliOlayID == null)
            {
                MessageBox.Show("Önce bir kart olayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bu kart olayını silmek istiyor musunuz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                kartIslem.KartOlayiSil(_seciliOlayID.Value);
                MessageBox.Show("Kart olayı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele(); Temizle();
            }
            catch (Exception ex) { MessageBox.Show("Silme hatası:\n\n" + ex.Message); }
        }

        private void btnListele_Click(object sender, EventArgs e) { Listele(); Temizle(); }
        private void btnTemizle_Click(object sender, EventArgs e) { Temizle(); }

        private void dgvKartlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvKartlar.CurrentRow == null) return;
            try
            {
                var row = dgvKartlar.CurrentRow;
                _seciliOlayID = Convert.ToInt32(row.Cells["ID"].Value);
                cmbMac.SelectedValue = Convert.ToInt32(row.Cells["Maç ID"].Value);
                cmbFutbolcu.SelectedValue = Convert.ToInt32(row.Cells["Futbolcu ID"].Value);

                string kart = row.Cells["Kart Türü"].Value?.ToString() ?? "";
                int idx = cmbKartTuru.Items.IndexOf(kart);
                if (idx >= 0) cmbKartTuru.SelectedIndex = idx;
                else if (!string.IsNullOrEmpty(kart))
                { cmbKartTuru.Items.Add(kart); cmbKartTuru.SelectedIndex = cmbKartTuru.Items.Count - 1; }

                if (row.Cells["Dakika"].Value != DBNull.Value)
                {
                    int d = Convert.ToInt32(row.Cells["Dakika"].Value);
                    numDakika.Value = Math.Max(1, Math.Min(130, d));
                }
                txtAciklama.Text = row.Cells["Açıklama"].Value?.ToString() ?? "";

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                lblDurum.Text = $"Seçili olay ID: {_seciliOlayID}";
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
                    $"[Futbolcu] LIKE '%{f}%' OR [Maç] LIKE '%{f}%' OR [Kart Türü] LIKE '%{f}%' OR [Açıklama] LIKE '%{f}%'";
                lblKayitSayisi.Text = $"Toplam: {_dt.DefaultView.Count} kart olayı";
            }
            catch { _dt.DefaultView.RowFilter = string.Empty; }
        }

        private void Temizle()
        {
            cmbMac.SelectedIndex = -1;
            cmbFutbolcu.SelectedIndex = -1;
            cmbKartTuru.SelectedIndex = -1;
            numDakika.Value = 1;
            txtAciklama.Clear();
            _seciliOlayID = null;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;
            if (dgvKartlar != null) dgvKartlar.ClearSelection();
            cmbMac.Focus();
        }
    }
}
