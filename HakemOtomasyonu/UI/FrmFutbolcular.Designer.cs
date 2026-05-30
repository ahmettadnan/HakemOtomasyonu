using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    partial class FrmFutbolcular
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private Panel pnlHeader;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel pnlForm;
        private GroupBox grpBilgi;
        private ComboBox cmbTakim;
        private TextBox txtAd, txtSoyad, txtFormaNo;
        private ComboBox cmbMevki, cmbCezaDurumu;
        private Label lblTakim, lblAd, lblSoyad, lblMevki, lblFormaNo, lblCezaDurumu;
        private Panel pnlButonlar;
        private Button btnEkle, btnGuncelle, btnSil, btnTemizle, btnListele;
        private Panel pnlGrid;
        private Panel pnlAra;
        private TextBox txtAra;
        private Label lblAra, lblKayitSayisi;
        private DataGridView dgvFutbolcular;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;

        private void InitializeComponent()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = FormStilleri.KoyuYesil };
            lblBaslik = new Label { AutoSize = true, Font = FormStilleri.BaslikFont, ForeColor = Color.White, Location = new Point(28, 12), Text = "FUTBOLCU YÖNETİM MODÜLÜ" };
            lblAltBaslik = new Label { AutoSize = true, Font = FormStilleri.AltBaslikFont, ForeColor = Color.FromArgb(186, 220, 204), Location = new Point(30, 47), Text = "Yerel Lig Hakem Kurulu Otomasyonu  •  Futbolcular" };
            pnlHeader.Controls.Add(lblAltBaslik); pnlHeader.Controls.Add(lblBaslik);

            pnlForm = new Panel { Dock = DockStyle.Left, Width = 440, BackColor = FormStilleri.ArkaPlan, Padding = new Padding(20) };

            grpBilgi = new GroupBox
            {
                Dock = DockStyle.Top,
                Height = 320,
                Text = "  Futbolcu Bilgileri  ",
                Font = FormStilleri.ButonFont,
                ForeColor = FormStilleri.KoyuYesil,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            int y = 45;
            lblTakim = new Label { Text = "Takım:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbTakim = new ComboBox { Location = new Point(160, y - 3), Size = new Size(220, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };

            y += 43;
            lblAd = new Label { Text = "Adı:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtAd = new TextBox { Location = new Point(160, y - 3), Size = new Size(220, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 64 };

            y += 43;
            lblSoyad = new Label { Text = "Soyadı:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtSoyad = new TextBox { Location = new Point(160, y - 3), Size = new Size(220, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 64 };

            y += 43;
            lblMevki = new Label { Text = "Mevki:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbMevki = new ComboBox { Location = new Point(160, y - 3), Size = new Size(220, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbMevki.Items.AddRange(new object[] { "Kaleci", "Stoper", "Bek", "Defansif Orta Saha", "Orta Saha", "Hücum Orta Saha", "Kanat", "Forvet" });

            y += 43;
            lblFormaNo = new Label { Text = "Forma No:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtFormaNo = new TextBox { Location = new Point(160, y - 3), Size = new Size(220, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 2 };

            y += 43;
            lblCezaDurumu = new Label { Text = "Ceza Durumu:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbCezaDurumu = new ComboBox { Location = new Point(160, y - 3), Size = new Size(220, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbCezaDurumu.Items.AddRange(new object[] { "Yok", "Cezalı" });

            grpBilgi.Controls.Add(cmbCezaDurumu); grpBilgi.Controls.Add(lblCezaDurumu);
            grpBilgi.Controls.Add(txtFormaNo); grpBilgi.Controls.Add(lblFormaNo);
            grpBilgi.Controls.Add(cmbMevki); grpBilgi.Controls.Add(lblMevki);
            grpBilgi.Controls.Add(txtSoyad); grpBilgi.Controls.Add(lblSoyad);
            grpBilgi.Controls.Add(txtAd); grpBilgi.Controls.Add(lblAd);
            grpBilgi.Controls.Add(cmbTakim); grpBilgi.Controls.Add(lblTakim);

            pnlButonlar = new Panel { Dock = DockStyle.Bottom, Height = 180, Padding = new Padding(5, 10, 5, 10) };
            btnEkle = FormStilleri.BicimlendirilmisButon("✚  EKLE", FormStilleri.AcikYesil);
            btnEkle.Location = new Point(10, 15); btnEkle.Size = new Size(180, 45); btnEkle.Click += btnEkle_Click;
            btnGuncelle = FormStilleri.BicimlendirilmisButon("↻  GÜNCELLE", FormStilleri.Turuncu);
            btnGuncelle.Location = new Point(200, 15); btnGuncelle.Size = new Size(180, 45); btnGuncelle.Enabled = false; btnGuncelle.Click += btnGuncelle_Click;
            btnSil = FormStilleri.BicimlendirilmisButon("✕  SİL", FormStilleri.Kirmizi);
            btnSil.Location = new Point(10, 70); btnSil.Size = new Size(180, 45); btnSil.Enabled = false; btnSil.Click += btnSil_Click;
            btnTemizle = FormStilleri.BicimlendirilmisButon("⌫  TEMİZLE", FormStilleri.Gri);
            btnTemizle.Location = new Point(200, 70); btnTemizle.Size = new Size(180, 45); btnTemizle.Click += btnTemizle_Click;
            btnListele = FormStilleri.BicimlendirilmisButon("↺  TÜM FUTBOLCULARI LİSTELE", FormStilleri.Mavi);
            btnListele.Location = new Point(10, 125); btnListele.Size = new Size(370, 40); btnListele.Click += btnListele_Click;

            pnlButonlar.Controls.Add(btnTemizle);
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Controls.Add(btnGuncelle);
            pnlButonlar.Controls.Add(btnEkle);
            pnlButonlar.Controls.Add(btnListele);

            pnlForm.Controls.Add(grpBilgi);
            pnlForm.Controls.Add(pnlButonlar);

            pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = FormStilleri.ArkaPlan, Padding = new Padding(15, 15, 20, 15) };

            pnlAra = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White, Padding = new Padding(15, 12, 15, 12) };
            lblAra = new Label { Text = "🔍 Ara:", Location = new Point(20, 18), AutoSize = true, Font = FormStilleri.ButonFont, ForeColor = FormStilleri.KoyuYesil };
            txtAra = new TextBox { Location = new Point(85, 16), Size = new Size(360, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle };
            txtAra.TextChanged += txtAra_TextChanged;
            lblKayitSayisi = new Label { Text = "Toplam: 0 kayıt", Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Italic), ForeColor = FormStilleri.Gri, Location = new Point(720, 18) };
            pnlAra.Controls.Add(lblKayitSayisi);
            pnlAra.Controls.Add(txtAra);
            pnlAra.Controls.Add(lblAra);

            dgvFutbolcular = new DataGridView { Dock = DockStyle.Fill };
            FormStilleri.IzgarayiBicimlendir(dgvFutbolcular);
            dgvFutbolcular.CellClick += dgvFutbolcular_CellClick;

            pnlGrid.Controls.Add(dgvFutbolcular);
            pnlGrid.Controls.Add(pnlAra);

            statusStrip = new StatusStrip { BackColor = FormStilleri.KoyuYesil, SizingGrip = false };
            lblDurum = new ToolStripStatusLabel { Text = "Hazır.", ForeColor = Color.White };
            statusStrip.Items.Add(lblDurum);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(1200, 720);
            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlForm);
            this.Controls.Add(statusStrip);
            this.Controls.Add(pnlHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1100, 680);
            this.Name = "FrmFutbolcular";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Futbolcu Yönetim Modülü - Hakem Kurulu Otomasyonu";
            this.Load += FrmFutbolcular_Load;
        }
        #endregion
    }
}
