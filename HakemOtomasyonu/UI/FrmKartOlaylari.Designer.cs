using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    partial class FrmKartOlaylari
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private Panel pnlHeader;
        private Label lblBaslik, lblAltBaslik;
        private Panel pnlForm;
        private GroupBox grpBilgi;
        private ComboBox cmbMac, cmbFutbolcu, cmbKartTuru;
        private NumericUpDown numDakika;
        private TextBox txtAciklama;
        private Label lblMac, lblFutbolcu, lblKartTuru, lblDakika, lblAciklama;
        private Panel pnlButonlar;
        private Button btnEkle, btnGuncelle, btnSil, btnTemizle, btnListele;
        private Panel pnlGrid;
        private Panel pnlAra;
        private TextBox txtAra;
        private Label lblAra, lblKayitSayisi;
        private DataGridView dgvKartlar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;

        private void InitializeComponent()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = FormStilleri.KoyuYesil };
            lblBaslik = new Label { AutoSize = true, Font = FormStilleri.BaslikFont, ForeColor = Color.White, Location = new Point(28, 12), Text = "KART OLAYI MODÜLÜ" };
            lblAltBaslik = new Label { AutoSize = true, Font = FormStilleri.AltBaslikFont, ForeColor = Color.FromArgb(186, 220, 204), Location = new Point(30, 47), Text = "Yerel Lig Hakem Kurulu Otomasyonu  •  Sarı / Kırmızı Kart Kayıtları" };
            pnlHeader.Controls.Add(lblAltBaslik); pnlHeader.Controls.Add(lblBaslik);

            pnlForm = new Panel { Dock = DockStyle.Left, Width = 480, BackColor = FormStilleri.ArkaPlan, Padding = new Padding(20) };

            grpBilgi = new GroupBox
            {
                Dock = DockStyle.Top,
                Height = 295,
                Text = "  Kart Olayı Bilgileri  ",
                Font = FormStilleri.ButonFont,
                ForeColor = FormStilleri.KoyuYesil,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            int y = 45;
            lblMac = new Label { Text = "Maç:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbMac = new ComboBox { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            y += 43;
            lblFutbolcu = new Label { Text = "Futbolcu:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbFutbolcu = new ComboBox { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            y += 43;
            lblKartTuru = new Label { Text = "Kart Türü:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbKartTuru = new ComboBox { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbKartTuru.Items.AddRange(new object[] { "Sarı", "Kırmızı" });
            y += 43;
            lblDakika = new Label { Text = "Dakika:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            numDakika = new NumericUpDown { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, Maximum = 130, Minimum = 1, Value = 1 };
            y += 43;
            lblAciklama = new Label { Text = "Açıklama:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtAciklama = new TextBox { Location = new Point(160, y - 3), Size = new Size(260, 50), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, Multiline = true, MaxLength = 250 };

            grpBilgi.Controls.Add(txtAciklama); grpBilgi.Controls.Add(lblAciklama);
            grpBilgi.Controls.Add(numDakika); grpBilgi.Controls.Add(lblDakika);
            grpBilgi.Controls.Add(cmbKartTuru); grpBilgi.Controls.Add(lblKartTuru);
            grpBilgi.Controls.Add(cmbFutbolcu); grpBilgi.Controls.Add(lblFutbolcu);
            grpBilgi.Controls.Add(cmbMac); grpBilgi.Controls.Add(lblMac);

            pnlButonlar = new Panel { Dock = DockStyle.Bottom, Height = 180, Padding = new Padding(5, 10, 5, 10) };
            btnEkle = FormStilleri.BicimlendirilmisButon("✚  KART EKLE", FormStilleri.AcikYesil);
            btnEkle.Location = new Point(10, 15); btnEkle.Size = new Size(200, 45); btnEkle.Click += btnEkle_Click;
            btnGuncelle = FormStilleri.BicimlendirilmisButon("↻  GÜNCELLE", FormStilleri.Turuncu);
            btnGuncelle.Location = new Point(220, 15); btnGuncelle.Size = new Size(200, 45); btnGuncelle.Enabled = false; btnGuncelle.Click += btnGuncelle_Click;
            btnSil = FormStilleri.BicimlendirilmisButon("✕  SİL", FormStilleri.Kirmizi);
            btnSil.Location = new Point(10, 70); btnSil.Size = new Size(200, 45); btnSil.Enabled = false; btnSil.Click += btnSil_Click;
            btnTemizle = FormStilleri.BicimlendirilmisButon("⌫  TEMİZLE", FormStilleri.Gri);
            btnTemizle.Location = new Point(220, 70); btnTemizle.Size = new Size(200, 45); btnTemizle.Click += btnTemizle_Click;
            btnListele = FormStilleri.BicimlendirilmisButon("↺  TÜM KART OLAYLARINI LİSTELE", FormStilleri.Mavi);
            btnListele.Location = new Point(10, 125); btnListele.Size = new Size(410, 40); btnListele.Click += btnListele_Click;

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
            lblKayitSayisi = new Label { Text = "Toplam: 0 kart olayı", Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Italic), ForeColor = FormStilleri.Gri, Location = new Point(720, 18) };
            pnlAra.Controls.Add(lblKayitSayisi);
            pnlAra.Controls.Add(txtAra);
            pnlAra.Controls.Add(lblAra);

            dgvKartlar = new DataGridView { Dock = DockStyle.Fill };
            FormStilleri.IzgarayiBicimlendir(dgvKartlar);
            dgvKartlar.CellClick += dgvKartlar_CellClick;

            pnlGrid.Controls.Add(dgvKartlar);
            pnlGrid.Controls.Add(pnlAra);

            statusStrip = new StatusStrip { BackColor = FormStilleri.KoyuYesil, SizingGrip = false };
            lblDurum = new ToolStripStatusLabel { Text = "Hazır.", ForeColor = Color.White };
            statusStrip.Items.Add(lblDurum);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(1320, 720);
            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlForm);
            this.Controls.Add(statusStrip);
            this.Controls.Add(pnlHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1200, 680);
            this.Name = "FrmKartOlaylari";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Kart Olayı Modülü - Hakem Kurulu Otomasyonu";
            this.Load += FrmKartOlaylari_Load;
        }
        #endregion
    }
}
