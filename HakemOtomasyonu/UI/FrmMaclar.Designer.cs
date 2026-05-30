using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    partial class FrmMaclar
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
        private ComboBox cmbEv, cmbDeplasman;
        private TextBox txtStadyum, txtSkor;
        private DateTimePicker dtpMacTarihi;
        private Label lblEv, lblDeplasman, lblStadyum, lblTarih, lblSkor;
        private Panel pnlButonlar;
        private Button btnEkle, btnGuncelle, btnSil, btnTemizle, btnListele;
        private Panel pnlGrid;
        private Panel pnlAra;
        private TextBox txtAra;
        private Label lblAra, lblKayitSayisi;
        private DataGridView dgvMaclar;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;

        private void InitializeComponent()
        {
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = FormStilleri.KoyuYesil };
            lblBaslik = new Label { AutoSize = true, Font = FormStilleri.BaslikFont, ForeColor = Color.White, Location = new Point(28, 12), Text = "MAÇ YÖNETİM MODÜLÜ" };
            lblAltBaslik = new Label { AutoSize = true, Font = FormStilleri.AltBaslikFont, ForeColor = Color.FromArgb(186, 220, 204), Location = new Point(30, 47), Text = "Yerel Lig Hakem Kurulu Otomasyonu  •  Maçlar / Fikstür" };
            pnlHeader.Controls.Add(lblAltBaslik); pnlHeader.Controls.Add(lblBaslik);

            pnlForm = new Panel { Dock = DockStyle.Left, Width = 460, BackColor = FormStilleri.ArkaPlan, Padding = new Padding(20) };

            grpBilgi = new GroupBox
            {
                Dock = DockStyle.Top,
                Height = 290,
                Text = "  Maç Bilgileri  ",
                Font = FormStilleri.ButonFont,
                ForeColor = FormStilleri.KoyuYesil,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            int y = 45;
            lblEv = new Label { Text = "Ev Sahibi:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbEv = new ComboBox { Location = new Point(160, y - 3), Size = new Size(240, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            y += 43;
            lblDeplasman = new Label { Text = "Deplasman:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            cmbDeplasman = new ComboBox { Location = new Point(160, y - 3), Size = new Size(240, 25), Font = FormStilleri.GenelFont, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            y += 43;
            lblStadyum = new Label { Text = "Stadyum:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtStadyum = new TextBox { Location = new Point(160, y - 3), Size = new Size(240, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 100 };
            y += 43;
            lblTarih = new Label { Text = "Tarih/Saat:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            dtpMacTarihi = new DateTimePicker { Location = new Point(160, y - 3), Size = new Size(240, 25), Font = FormStilleri.GenelFont, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };
            y += 43;
            lblSkor = new Label { Text = "Skor:", Location = new Point(20, y), AutoSize = true, Font = FormStilleri.GenelFont, ForeColor = Color.FromArgb(60, 70, 80) };
            txtSkor = new TextBox { Location = new Point(160, y - 3), Size = new Size(240, 25), Font = FormStilleri.GenelFont, BorderStyle = BorderStyle.FixedSingle, MaxLength = 10 };

            grpBilgi.Controls.Add(txtSkor); grpBilgi.Controls.Add(lblSkor);
            grpBilgi.Controls.Add(dtpMacTarihi); grpBilgi.Controls.Add(lblTarih);
            grpBilgi.Controls.Add(txtStadyum); grpBilgi.Controls.Add(lblStadyum);
            grpBilgi.Controls.Add(cmbDeplasman); grpBilgi.Controls.Add(lblDeplasman);
            grpBilgi.Controls.Add(cmbEv); grpBilgi.Controls.Add(lblEv);

            pnlButonlar = new Panel { Dock = DockStyle.Bottom, Height = 180, Padding = new Padding(5, 10, 5, 10) };
            btnEkle = FormStilleri.BicimlendirilmisButon("✚  EKLE", FormStilleri.AcikYesil);
            btnEkle.Location = new Point(10, 15); btnEkle.Size = new Size(190, 45); btnEkle.Click += btnEkle_Click;
            btnGuncelle = FormStilleri.BicimlendirilmisButon("↻  GÜNCELLE", FormStilleri.Turuncu);
            btnGuncelle.Location = new Point(210, 15); btnGuncelle.Size = new Size(190, 45); btnGuncelle.Enabled = false; btnGuncelle.Click += btnGuncelle_Click;
            btnSil = FormStilleri.BicimlendirilmisButon("✕  SİL", FormStilleri.Kirmizi);
            btnSil.Location = new Point(10, 70); btnSil.Size = new Size(190, 45); btnSil.Enabled = false; btnSil.Click += btnSil_Click;
            btnTemizle = FormStilleri.BicimlendirilmisButon("⌫  TEMİZLE", FormStilleri.Gri);
            btnTemizle.Location = new Point(210, 70); btnTemizle.Size = new Size(190, 45); btnTemizle.Click += btnTemizle_Click;
            btnListele = FormStilleri.BicimlendirilmisButon("↺  TÜM MAÇLARI LİSTELE", FormStilleri.Mavi);
            btnListele.Location = new Point(10, 125); btnListele.Size = new Size(390, 40); btnListele.Click += btnListele_Click;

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

            dgvMaclar = new DataGridView { Dock = DockStyle.Fill };
            FormStilleri.IzgarayiBicimlendir(dgvMaclar);
            dgvMaclar.CellClick += dgvMaclar_CellClick;

            pnlGrid.Controls.Add(dgvMaclar);
            pnlGrid.Controls.Add(pnlAra);

            statusStrip = new StatusStrip { BackColor = FormStilleri.KoyuYesil, SizingGrip = false };
            lblDurum = new ToolStripStatusLabel { Text = "Hazır.", ForeColor = Color.White };
            statusStrip.Items.Add(lblDurum);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlForm);
            this.Controls.Add(statusStrip);
            this.Controls.Add(pnlHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(1180, 680);
            this.Name = "FrmMaclar";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Maç Yönetim Modülü - Hakem Kurulu Otomasyonu";
            this.Load += FrmMaclar_Load;
        }
        #endregion
    }
}
