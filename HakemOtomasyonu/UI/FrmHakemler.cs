using System;
using System.Data;
using System.Windows.Forms;
using HakemOtomasyonu.BL;

namespace HakemOtomasyonu.UI
{
    public partial class FrmHakemler : Form
    {
        private readonly HakemBL hakemIslem = new HakemBL();
        private DataTable _dt;
        private int? _seciliHakemID = null;

        public FrmHakemler()
        {
            InitializeComponent();
        }

        private void FrmHakemler_Load(object sender, EventArgs e)
        {
            cmbKlasman.SelectedIndex = -1;
            cmbLisansDurumu.SelectedIndex = 0;
            Listele();
        }

        // HOCANIN KURALI: UI'da SQL yok, sadece BL'deki metod çağrılır.
        private void Listele()
        {
            try
            {
                _dt = hakemIslem.HakemleriGetir();
                dgvHakemler.DataSource = _dt;
                AyarlaIzgaraGorunumu();
                lblKayitSayisi.Text = $"Toplam: {_dt.Rows.Count} kayıt";
                lblDurum.Text = "Hakem listesi başarıyla yenilendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler listelenirken bir hata oluştu:\n\n" + ex.Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "Listeleme başarısız.";
            }
        }

        private void AyarlaIzgaraGorunumu()
        {
            if (dgvHakemler.Columns.Count == 0) return;

            if (dgvHakemler.Columns.Contains("ID"))
            {
                dgvHakemler.Columns["ID"].FillWeight = 50;
                dgvHakemler.Columns["ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvHakemler.Columns.Contains("Taban Ücret"))
            {
                dgvHakemler.Columns["Taban Ücret"].DefaultCellStyle.Format = "N2";
                dgvHakemler.Columns["Taban Ücret"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvHakemler.Columns.Contains("Lisans Durumu"))
            {
                dgvHakemler.Columns["Lisans Durumu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgvHakemler.ClearSelection();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
            KutulariTemizle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirdiGecerliMi(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal.TryParse(txtTabanUcret.Text, out decimal ucret);
                hakemIslem.HakemEkle(
                    txtAd.Text.Trim(),
                    txtSoyad.Text.Trim(),
                    cmbKlasman.SelectedItem.ToString(),
                    txtTelefon.Text.Trim(),
                    ucret);

                MessageBox.Show("Yeni hakem başarıyla sisteme eklendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                KutulariTemizle();
                lblDurum.Text = $"Yeni hakem eklendi: {txtAd.Text} {txtSoyad.Text}".Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme işlemi sırasında bir hata oluştu:\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // BUG FIX: Önce gerçekten bir hakem seçili mi diye kontrol ediyoruz.
            // Daha önce KutulariTemizle çağrıldıktan sonra dgvHakemler.CurrentRow hâlâ
            // eski satırı işaret ediyor ve butona tekrar basılırsa boş değerler veritabanına yazılıp
            // satır verileri SİLİNMİŞ gibi görünüyordu. Artık seçili hakem ID'sini kendi
            // değişkenimizde tutuyoruz; temizlikten sonra bu değer null olduğu için güncelleme yapılamaz.
            if (_seciliHakemID == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz hakemi tablodan seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!GirdiGecerliMi(out string hata))
            {
                MessageBox.Show(hata, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal.TryParse(txtTabanUcret.Text, out decimal ucret);
                hakemIslem.HakemGuncelle(
                    _seciliHakemID.Value,
                    txtAd.Text.Trim(),
                    txtSoyad.Text.Trim(),
                    cmbKlasman.SelectedItem.ToString(),
                    txtTelefon.Text.Trim(),
                    ucret,
                    cmbLisansDurumu.SelectedItem?.ToString() ?? "Aktif");

                MessageBox.Show("Hakem bilgileri başarıyla güncellendi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                KutulariTemizle();
                lblDurum.Text = "Güncelleme başarıyla tamamlandı.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında bir hata oluştu:\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliHakemID == null)
            {
                MessageBox.Show("Lütfen silmek için önce tablodan bir hakem seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show(
                $"\"{txtAd.Text} {txtSoyad.Text}\" isimli hakemi silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz.",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                hakemIslem.HakemSil(_seciliHakemID.Value);
                MessageBox.Show("Hakem sistemden silindi.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Listele();
                KutulariTemizle();
                lblDurum.Text = "Hakem silindi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi sırasında bir hata oluştu:\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            KutulariTemizle();
            lblDurum.Text = "Form temizlendi.";
        }

        private void dgvHakemler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvHakemler.CurrentRow == null) return;

            try
            {
                var row = dgvHakemler.CurrentRow;

                _seciliHakemID = Convert.ToInt32(row.Cells["ID"].Value);

                txtAd.Text = SafeText(row.Cells["Adı"].Value);
                txtSoyad.Text = SafeText(row.Cells["Soyadı"].Value);
                txtTelefon.Text = SafeText(row.Cells["Telefon"].Value);
                txtTabanUcret.Text = SafeText(row.Cells["Taban Ücret"].Value);

                SetCombo(cmbKlasman, SafeText(row.Cells["Klasman"].Value));
                SetCombo(cmbLisansDurumu, SafeText(row.Cells["Lisans Durumu"].Value));

                btnGuncelle.Enabled = true;
                btnSil.Enabled = true;
                lblDurum.Text = $"Seçili hakem: {txtAd.Text} {txtSoyad.Text} (ID: {_seciliHakemID})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler kutulara aktarılırken bir sorun oluştu:\n\n" + ex.Message,
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (_dt == null) return;
            string filtre = txtAra.Text.Replace("'", "''");
            try
            {
                _dt.DefaultView.RowFilter =
                    $"CONVERT([ID], 'System.String') LIKE '%{filtre}%' OR " +
                    $"[Adı] LIKE '%{filtre}%' OR " +
                    $"[Soyadı] LIKE '%{filtre}%' OR " +
                    $"[Klasman] LIKE '%{filtre}%' OR " +
                    $"[Lisans Durumu] LIKE '%{filtre}%' OR " +
                    $"[Telefon] LIKE '%{filtre}%'";
                lblKayitSayisi.Text = $"Toplam: {_dt.DefaultView.Count} kayıt";
            }
            catch
            {
                _dt.DefaultView.RowFilter = string.Empty;
            }
        }

        private bool GirdiGecerliMi(out string hata)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text)) { hata = "Lütfen hakemin adını girin."; return false; }
            if (string.IsNullOrWhiteSpace(txtSoyad.Text)) { hata = "Lütfen hakemin soyadını girin."; return false; }
            if (cmbKlasman.SelectedIndex < 0) { hata = "Lütfen klasman seçin."; return false; }
            if (string.IsNullOrWhiteSpace(txtTelefon.Text)) { hata = "Lütfen telefon numarasını girin."; return false; }
            if (string.IsNullOrWhiteSpace(txtTabanUcret.Text)) { hata = "Lütfen taban ücreti girin."; return false; }
            if (!decimal.TryParse(txtTabanUcret.Text, out decimal ucret) || ucret < 0)
            {
                hata = "Taban ücret geçerli bir sayı olmalıdır (örn. 8000,00).";
                return false;
            }
            hata = string.Empty;
            return true;
        }

        private void KutulariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtTabanUcret.Clear();
            cmbKlasman.SelectedIndex = -1;
            cmbLisansDurumu.SelectedIndex = 0;

            _seciliHakemID = null;
            btnGuncelle.Enabled = false;
            btnSil.Enabled = false;

            if (dgvHakemler != null) dgvHakemler.ClearSelection();
            txtAd.Focus();
        }

        private static string SafeText(object value)
        {
            return value == null || value == DBNull.Value ? string.Empty : value.ToString();
        }

        private static void SetCombo(ComboBox cmb, string deger)
        {
            int idx = cmb.Items.IndexOf(deger);
            if (idx >= 0) cmb.SelectedIndex = idx;
            else if (!string.IsNullOrEmpty(deger))
            {
                cmb.Items.Add(deger);
                cmb.SelectedIndex = cmb.Items.Count - 1;
            }
            else cmb.SelectedIndex = -1;
        }
    }
}
