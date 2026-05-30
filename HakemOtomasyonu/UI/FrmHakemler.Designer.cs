namespace HakemOtomasyonu.UI
{
    partial class FrmHakemler
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.grpBilgi = new System.Windows.Forms.GroupBox();
            this.cmbKlasman = new System.Windows.Forms.ComboBox();
            this.cmbLisansDurumu = new System.Windows.Forms.ComboBox();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtTabanUcret = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblKlasman = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblTabanUcret = new System.Windows.Forms.Label();
            this.lblLisansDurumu = new System.Windows.Forms.Label();
            this.pnlButonlar = new System.Windows.Forms.Panel();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvHakemler = new System.Windows.Forms.DataGridView();
            this.pnlAra = new System.Windows.Forms.Panel();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.grpBilgi.SuspendLayout();
            this.pnlButonlar.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHakemler)).BeginInit();
            this.pnlAra.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1320, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(28, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(328, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "HAKEM YÖNETİM MODÜLÜ";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(220)))), ((int)(((byte)(204)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(30, 47);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(335, 19);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Yerel Lig Hakem Kurulu Otomasyonu  •  Hakemler";
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlForm.Controls.Add(this.grpBilgi);
            this.pnlForm.Controls.Add(this.pnlButonlar);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlForm.Location = new System.Drawing.Point(0, 80);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new System.Windows.Forms.Padding(20);
            this.pnlForm.Size = new System.Drawing.Size(440, 678);
            this.pnlForm.TabIndex = 1;
            // 
            // grpBilgi
            // 
            this.grpBilgi.BackColor = System.Drawing.Color.White;
            this.grpBilgi.Controls.Add(this.cmbLisansDurumu);
            this.grpBilgi.Controls.Add(this.cmbKlasman);
            this.grpBilgi.Controls.Add(this.txtTabanUcret);
            this.grpBilgi.Controls.Add(this.txtTelefon);
            this.grpBilgi.Controls.Add(this.txtSoyad);
            this.grpBilgi.Controls.Add(this.txtAd);
            this.grpBilgi.Controls.Add(this.lblLisansDurumu);
            this.grpBilgi.Controls.Add(this.lblTabanUcret);
            this.grpBilgi.Controls.Add(this.lblTelefon);
            this.grpBilgi.Controls.Add(this.lblKlasman);
            this.grpBilgi.Controls.Add(this.lblSoyad);
            this.grpBilgi.Controls.Add(this.lblAd);
            this.grpBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBilgi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.grpBilgi.Location = new System.Drawing.Point(20, 20);
            this.grpBilgi.Name = "grpBilgi";
            this.grpBilgi.Padding = new System.Windows.Forms.Padding(15);
            this.grpBilgi.Size = new System.Drawing.Size(400, 380);
            this.grpBilgi.TabIndex = 0;
            this.grpBilgi.TabStop = false;
            this.grpBilgi.Text = "  Hakem Bilgileri  ";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.lblAd.Location = new System.Drawing.Point(20, 45);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(33, 17);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Adı:";
            // 
            // txtAd
            // 
            this.txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAd.Location = new System.Drawing.Point(160, 42);
            this.txtAd.MaxLength = 64;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(220, 25);
            this.txtAd.TabIndex = 0;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.lblSoyad.Location = new System.Drawing.Point(20, 88);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(58, 17);
            this.lblSoyad.TabIndex = 1;
            this.lblSoyad.Text = "Soyadı:";
            // 
            // txtSoyad
            // 
            this.txtSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSoyad.Location = new System.Drawing.Point(160, 85);
            this.txtSoyad.MaxLength = 64;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(220, 25);
            this.txtSoyad.TabIndex = 1;
            // 
            // lblKlasman
            // 
            this.lblKlasman.AutoSize = true;
            this.lblKlasman.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKlasman.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.lblKlasman.Location = new System.Drawing.Point(20, 131);
            this.lblKlasman.Name = "lblKlasman";
            this.lblKlasman.Size = new System.Drawing.Size(70, 17);
            this.lblKlasman.TabIndex = 2;
            this.lblKlasman.Text = "Klasman:";
            // 
            // cmbKlasman
            // 
            this.cmbKlasman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKlasman.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbKlasman.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbKlasman.FormattingEnabled = true;
            this.cmbKlasman.Items.AddRange(new object[] {
                "Aday",
                "İl",
                "Bölgesel",
                "Klasman",
                "Süper Lig",
                "FIFA"});
            this.cmbKlasman.Location = new System.Drawing.Point(160, 128);
            this.cmbKlasman.Name = "cmbKlasman";
            this.cmbKlasman.Size = new System.Drawing.Size(220, 25);
            this.cmbKlasman.TabIndex = 2;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTelefon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.lblTelefon.Location = new System.Drawing.Point(20, 174);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(64, 17);
            this.lblTelefon.TabIndex = 3;
            this.lblTelefon.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTelefon.Location = new System.Drawing.Point(160, 171);
            this.txtTelefon.MaxLength = 15;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(220, 25);
            this.txtTelefon.TabIndex = 3;
            // 
            // lblTabanUcret
            // 
            this.lblTabanUcret.AutoSize = true;
            this.lblTabanUcret.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTabanUcret.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.lblTabanUcret.Location = new System.Drawing.Point(20, 217);
            this.lblTabanUcret.Name = "lblTabanUcret";
            this.lblTabanUcret.Size = new System.Drawing.Size(95, 17);
            this.lblTabanUcret.TabIndex = 4;
            this.lblTabanUcret.Text = "Taban Ücret:";
            // 
            // txtTabanUcret
            // 
            this.txtTabanUcret.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTabanUcret.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTabanUcret.Location = new System.Drawing.Point(160, 214);
            this.txtTabanUcret.MaxLength = 12;
            this.txtTabanUcret.Name = "txtTabanUcret";
            this.txtTabanUcret.Size = new System.Drawing.Size(220, 25);
            this.txtTabanUcret.TabIndex = 4;
            // 
            // lblLisansDurumu
            // 
            this.lblLisansDurumu.AutoSize = true;
            this.lblLisansDurumu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLisansDurumu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(70)))), ((int)(((byte)(80)))));
            this.lblLisansDurumu.Location = new System.Drawing.Point(20, 260);
            this.lblLisansDurumu.Name = "lblLisansDurumu";
            this.lblLisansDurumu.Size = new System.Drawing.Size(112, 17);
            this.lblLisansDurumu.TabIndex = 5;
            this.lblLisansDurumu.Text = "Lisans Durumu:";
            // 
            // cmbLisansDurumu
            // 
            this.cmbLisansDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLisansDurumu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLisansDurumu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbLisansDurumu.FormattingEnabled = true;
            this.cmbLisansDurumu.Items.AddRange(new object[] {
                "Aktif",
                "Pasif",
                "Askıda"});
            this.cmbLisansDurumu.Location = new System.Drawing.Point(160, 257);
            this.cmbLisansDurumu.Name = "cmbLisansDurumu";
            this.cmbLisansDurumu.Size = new System.Drawing.Size(220, 25);
            this.cmbLisansDurumu.TabIndex = 5;
            // 
            // pnlButonlar
            // 
            this.pnlButonlar.BackColor = System.Drawing.Color.Transparent;
            this.pnlButonlar.Controls.Add(this.btnTemizle);
            this.pnlButonlar.Controls.Add(this.btnListele);
            this.pnlButonlar.Controls.Add(this.btnSil);
            this.pnlButonlar.Controls.Add(this.btnGuncelle);
            this.pnlButonlar.Controls.Add(this.btnEkle);
            this.pnlButonlar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButonlar.Location = new System.Drawing.Point(20, 478);
            this.pnlButonlar.Name = "pnlButonlar";
            this.pnlButonlar.Padding = new System.Windows.Forms.Padding(5, 10, 5, 10);
            this.pnlButonlar.Size = new System.Drawing.Size(400, 180);
            this.pnlButonlar.TabIndex = 1;
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(140)))), ((int)(((byte)(90)))));
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(10, 15);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(180, 45);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "✚  EKLE";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(155)))), ((int)(((byte)(40)))));
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.Enabled = false;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(200, 15);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(180, 45);
            this.btnGuncelle.TabIndex = 1;
            this.btnGuncelle.Text = "↻  GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.Enabled = false;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(10, 70);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(180, 45);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "✕  SİL";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTemizle.ForeColor = System.Drawing.Color.White;
            this.btnTemizle.Location = new System.Drawing.Point(200, 70);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(180, 45);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "⌫  TEMİZLE";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnListele
            // 
            this.btnListele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(110)))), ((int)(((byte)(180)))));
            this.btnListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListele.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.ForeColor = System.Drawing.Color.White;
            this.btnListele.Location = new System.Drawing.Point(10, 125);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(370, 40);
            this.btnListele.TabIndex = 4;
            this.btnListele.Text = "↺  TÜM HAKEMLERİ LİSTELE";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlGrid.Controls.Add(this.dgvHakemler);
            this.pnlGrid.Controls.Add(this.pnlAra);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(440, 80);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(15, 15, 20, 15);
            this.pnlGrid.Size = new System.Drawing.Size(880, 656);
            this.pnlGrid.TabIndex = 2;
            // 
            // pnlAra
            // 
            this.pnlAra.BackColor = System.Drawing.Color.White;
            this.pnlAra.Controls.Add(this.lblKayitSayisi);
            this.pnlAra.Controls.Add(this.txtAra);
            this.pnlAra.Controls.Add(this.lblAra);
            this.pnlAra.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAra.Location = new System.Drawing.Point(15, 15);
            this.pnlAra.Name = "pnlAra";
            this.pnlAra.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
            this.pnlAra.Size = new System.Drawing.Size(845, 60);
            this.pnlAra.TabIndex = 0;
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.lblAra.Location = new System.Drawing.Point(20, 18);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(53, 19);
            this.lblAra.TabIndex = 0;
            this.lblAra.Text = "🔍 Ara:";
            // 
            // txtAra
            // 
            this.txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAra.Location = new System.Drawing.Point(85, 16);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(360, 25);
            this.txtAra.TabIndex = 1;
            this.txtAra.TextChanged += new System.EventHandler(this.txtAra_TextChanged);
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right))));
            this.lblKayitSayisi.AutoSize = true;
            this.lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitSayisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(120)))), ((int)(((byte)(135)))));
            this.lblKayitSayisi.Location = new System.Drawing.Point(720, 18);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(89, 17);
            this.lblKayitSayisi.TabIndex = 2;
            this.lblKayitSayisi.Text = "Toplam: 0 kayıt";
            // 
            // dgvHakemler
            // 
            this.dgvHakemler.AllowUserToAddRows = false;
            this.dgvHakemler.AllowUserToDeleteRows = false;
            this.dgvHakemler.AllowUserToResizeRows = false;
            this.dgvHakemler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHakemler.BackgroundColor = System.Drawing.Color.White;
            this.dgvHakemler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvHakemler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHakemler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvHakemler.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.dgvHakemler.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvHakemler.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvHakemler.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.dgvHakemler.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvHakemler.ColumnHeadersHeight = 42;
            this.dgvHakemler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHakemler.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dgvHakemler.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.dgvHakemler.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.dgvHakemler.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvHakemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHakemler.EnableHeadersVisualStyles = false;
            this.dgvHakemler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(240)))));
            this.dgvHakemler.Location = new System.Drawing.Point(15, 75);
            this.dgvHakemler.Name = "dgvHakemler";
            this.dgvHakemler.ReadOnly = true;
            this.dgvHakemler.RowHeadersVisible = false;
            this.dgvHakemler.RowTemplate.Height = 36;
            this.dgvHakemler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHakemler.Size = new System.Drawing.Size(845, 566);
            this.dgvHakemler.TabIndex = 1;
            this.dgvHakemler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHakemler_CellClick);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(95)))), ((int)(((byte)(64)))));
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum});
            this.statusStrip.Location = new System.Drawing.Point(0, 736);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1320, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 3;
            // 
            // lblDurum
            // 
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(40, 17);
            this.lblDurum.Text = "Hazır.";
            // 
            // FrmHakemler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1320, 758);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "FrmHakemler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hakem Yönetim Modülü - Hakem Kurulu Otomasyonu";
            this.Load += new System.EventHandler(this.FrmHakemler_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.grpBilgi.ResumeLayout(false);
            this.grpBilgi.PerformLayout();
            this.pnlButonlar.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHakemler)).EndInit();
            this.pnlAra.ResumeLayout(false);
            this.pnlAra.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.GroupBox grpBilgi;
        private System.Windows.Forms.ComboBox cmbKlasman;
        private System.Windows.Forms.ComboBox cmbLisansDurumu;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtTabanUcret;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.Label lblKlasman;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblTabanUcret;
        private System.Windows.Forms.Label lblLisansDurumu;
        private System.Windows.Forms.Panel pnlButonlar;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvHakemler;
        private System.Windows.Forms.Panel pnlAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.Label lblKayitSayisi;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
    }
}
