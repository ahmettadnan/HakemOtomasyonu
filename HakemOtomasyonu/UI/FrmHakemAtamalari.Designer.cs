using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    partial class FrmHakemAtamalari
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
        private ComboBox cmbMac, cmbHakem, cmbGorev;
        private NumericUpDown numPerformans;
        private Label lblMac, lblHakem, lblGorev, lblPerformans;
        private Panel pnlButonlar;
        private Button btnEkle, btnGuncelle, btnSil, btnTemizle, btnListele;
        private Panel pnlGrid;
        private Panel pnlAra;
        private TextBox txtAra;
        private Label lblAra, lblKayitSayisi;
        private DataGridView dgvAtamalar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;

        private void InitializeComponent()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = FormStilleri.KoyuYesil };
            lblBaslik = new Label { AutoSize = true, Font = FormStilleri.BaslikFont, ForeColor = Color.White, Location = new Point(28, 12), Text = "HAKEM ATAMA MODÜLÜ" };
            lblAltBaslik = new Label { AutoSize = true, Font = FormStilleri.AltBaslikFont, ForeColor = Color.FromArgb(186, 220, 204), Location = new Point(30, 47), Text = "Yerel Lig Hakem Kurulu Otomasyonu  •  Hakem Atamaları & Performans" };
            pnlHeader.Controls.Add(lblAltBaslik); pnlHeader.Controls.Add(lblBaslik);

            pnlForm = new Panel { Dock = DockStyle.Left, Width = 480, BackColor = FormStilleri.ArkaPlan, Padding = new Padding(20) };

            grpBilgi = new GroupBox
            {
                Dock = DockStyle.Top,
                Height = 250,
                Text = "  Atama Bilgileri  ",
                Font = FormStilleri.ButonFont,
                ForeColor = FormStilleri.KoyuYesil,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            int y = 45;
            lblMac = new Label { Text = "Maç:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbMac = new ComboBox { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            y += 43;
            lblHakem = new Label { Text = "Hakem:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbHakem = new ComboBox { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            y += 43;
            lblGorev = new Label { Text = "Görev:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbGorev = new ComboBox { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbGorev.Items.AddRange(new object[] { "Orta Hakem", "1. Yardımcı", "2. Yardımcı", "4. Hakem", "Gözlemci" });
            y += 43;
            lblPerformans = new Label { Text = "Performans (0-100):", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            numPerformans = new NumericUpDown { Location = new Point(160, y - 3), Size = new Size(260, 25), Font = FormStilleri.GenelFont, Maximum = 100, Minimum = 0, Increment = 1 };

            grpBilgi.Controls.Add(numPerformans); grpBilgi.Controls.Add(lblPerformans);
            grpBilgi.Controls.Add(cmbGorev); grpBilgi.Controls.Add(lblGorev);
            grpBilgi.Controls.Add(cmbHakem); grpBilgi.Controls.Add(lblHakem);
            grpBilgi.Controls.Add(cmbMac); grpBilgi.Controls.Add(lblMac);

            pnlButonlar = new Panel { Dock = DockStyle.Bottom, Height = 180, Padding = new Padding(5, 10, 5, 10) };
            btnEkle = FormStilleri.BicimlendirilmisButon("✚  ATAMA EKLE", FormStilleri.AcikYesil);
            btnEkle.Location = new Point(10, 15); btnEkle.Size = new Size(200, 45); btnEkle.Click += btnEkle_Click;
            btnGuncelle = FormStilleri.BicimlendirilmisButon("↻  GÜNCELLE", FormStilleri.Turuncu);
            btnGuncelle.Location = new Point(220, 15); btnGuncelle.Size = new Size(200, 45); btnGuncelle.Enabled = false; btnGuncelle.Click += btnGuncelle_Click;
            btnSil = FormStilleri.BicimlendirilmisButon("✕  SİL", FormStilleri.Kirmizi);
            btnSil.Location = new Point(10, 70); btnSil.Size = new Size(200, 45); btnSil.Enabled = false; btnSil.Click += btnSil_Click;
            btnTemizle = FormStilleri.BicimlendirilmisButon("⌫  TEMİZLE", FormStilleri.Gri);
            btnTemizle.Location = new Point(220, 70); btnTemizle.Size = new Size(200, 45); btnTemizle.Click += btnTemizle_Click;
            btnListele = FormStilleri.BicimlendirilmisButon("↺  TÜM ATAMALARI LİSTELE", FormStilleri.Mavi);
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
            lblKayitSayisi = new Label { Text = "Toplam: 0 atama", Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Italic), ForeColor = FormStilleri.Gri, Location = new Point(720, 18) };
            pnlAra.Controls.Add(lblKayitSayisi);
            pnlAra.Controls.Add(txtAra);
            pnlAra.Controls.Add(lblAra);

            dgvAtamalar = new DataGridView { Dock = DockStyle.Fill };
            FormStilleri.IzgarayiBicimlendir(dgvAtamalar);
            dgvAtamalar.CellClick += dgvAtamalar_CellClick;

            pnlGrid.Controls.Add(dgvAtamalar);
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
            this.Name = "FrmHakemAtamalari";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hakem Atama Modülü - Hakem Kurulu Otomasyonu";
            this.Load += FrmHakemAtamalari_Load;
        }
        #endregion
    }
}
