using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    partial class FrmTakimlar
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
        private TextBox txtTakimAdi;
        private TextBox txtKurulusYili;
        private TextBox txtSehir;
        private ComboBox cmbLigKategorisi;
        private Label lblTakimAdi;
        private Label lblKurulusYili;
        private Label lblSehir;
        private Label lblLigKategorisi;
        private Panel pnlButonlar;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnListele;
        private Panel pnlGrid;
        private Panel pnlAra;
        private TextBox txtAra;
        private Label lblAra;
        private Label lblKayitSayisi;
        private DataGridView dgvTakimlar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;

        private void InitializeComponent()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = FormStilleri.KoyuYesil };
            lblBaslik = new Label { AutoSize = true, Font = FormStilleri.BaslikFont, ForeColor = Color.White, Location = new Point(28, 12), Text = "TAKIM YÖNETİM MODÜLÜ" };
            lblAltBaslik = new Label { AutoSize = true, Font = FormStilleri.AltBaslikFont, ForeColor = Color.FromArgb(186, 220, 204), Location = new Point(30, 47), Text = "Yerel Lig Hakem Kurulu Otomasyonu  •  Takımlar" };
            pnlHeader.Controls.Add(lblAltBaslik); pnlHeader.Controls.Add(lblBaslik);

            pnlForm = new Panel { Dock = DockStyle.Left, Width = 440, BackColor = FormStilleri.ArkaPlan, Padding = new Padding(20) };

            grpBilgi = new GroupBox
            {
                Dock = DockStyle.Top,
                Height = 290,
                Text = "  Takım Bilgileri  ",
                Font = FormStilleri.ButonFont,
                ForeColor = FormStilleri.KoyuYesil,
                BackColor = Color.White,
                Padding = new Padding(15)
            };
            lblTakimAdi = new Label { Text = "Takım Adı:", Location = new Point(20, 45), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtTakimAdi = new TextBox { Location = new Point(160, 42), Size = new Size(220, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 100 };
            lblKurulusYili = new Label { Text = "Kuruluş Yılı:", Location = new Point(20, 88), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtKurulusYili = new TextBox { Location = new Point(160, 85), Size = new Size(220, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 4 };
            lblSehir = new Label { Text = "Şehir:", Location = new Point(20, 131), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtSehir = new TextBox { Location = new Point(160, 128), Size = new Size(220, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 64 };
            lblLigKategorisi = new Label { Text = "Lig Kategorisi:", Location = new Point(20, 174), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbLigKategorisi = new ComboBox { Location = new Point(160, 171), Size = new Size(220, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbLigKategorisi.Items.AddRange(new object[] { "Süper Lig", "1. Lig", "2. Lig", "3. Lig", "Bölgesel Amatör", "Süper Amatör", "İl Amatör" });

            grpBilgi.Controls.Add(cmbLigKategorisi);
            grpBilgi.Controls.Add(lblLigKategorisi);
            grpBilgi.Controls.Add(txtSehir);
            grpBilgi.Controls.Add(lblSehir);
            grpBilgi.Controls.Add(txtKurulusYili);
            grpBilgi.Controls.Add(lblKurulusYili);
            grpBilgi.Controls.Add(txtTakimAdi);
            grpBilgi.Controls.Add(lblTakimAdi);

            pnlButonlar = new Panel { Dock = DockStyle.Bottom, Height = 180, Padding = new Padding(5, 10, 5, 10) };
            btnEkle = FormStilleri.BicimlendirilmisButon("✚  EKLE", FormStilleri.AcikYesil);
            btnEkle.Location = new Point(10, 15); btnEkle.Size = new Size(180, 45); btnEkle.Click += btnEkle_Click;
            btnGuncelle = FormStilleri.BicimlendirilmisButon("↻  GÜNCELLE", FormStilleri.Turuncu);
            btnGuncelle.Location = new Point(200, 15); btnGuncelle.Size = new Size(180, 45); btnGuncelle.Enabled = false; btnGuncelle.Click += btnGuncelle_Click;
            btnSil = FormStilleri.BicimlendirilmisButon("✕  SİL", FormStilleri.Kirmizi);
            btnSil.Location = new Point(10, 70); btnSil.Size = new Size(180, 45); btnSil.Enabled = false; btnSil.Click += btnSil_Click;
            btnTemizle = FormStilleri.BicimlendirilmisButon("⌫  TEMİZLE", FormStilleri.Gri);
            btnTemizle.Location = new Point(200, 70); btnTemizle.Size = new Size(180, 45); btnTemizle.Click += btnTemizle_Click;
            btnListele = FormStilleri.BicimlendirilmisButon("↺  TÜM TAKIMLARI LİSTELE", FormStilleri.Mavi);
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
            lblKayitSayisi = new Label
            {
                Text = "Toplam: 0 kayıt",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                ForeColor = FormStilleri.Gri,
                Location = new Point(720, 18)
            };
            pnlAra.Controls.Add(lblKayitSayisi);
            pnlAra.Controls.Add(txtAra);
            pnlAra.Controls.Add(lblAra);

            dgvTakimlar = new DataGridView { Dock = DockStyle.Fill };
            FormStilleri.IzgarayiBicimlendir(dgvTakimlar);
            dgvTakimlar.CellClick += dgvTakimlar_CellClick;

            pnlGrid.Controls.Add(dgvTakimlar);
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
            this.Name = "FrmTakimlar";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Takım Yönetim Modülü - Hakem Kurulu Otomasyonu";
            this.Load += FrmTakimlar_Load;
        }
        #endregion
    }
}
