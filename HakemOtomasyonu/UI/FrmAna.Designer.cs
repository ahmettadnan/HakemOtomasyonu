using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    partial class FrmAna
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
        private FlowLayoutPanel pnlTiles;
        private Panel pnlAltBilgi;
        private Label lblOgrenci;
        private Button btnCikis;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            pnlHeader = new Panel
            {
                BackColor = Color.FromArgb(20, 95, 64),
                Dock = DockStyle.Top,
                Height = 110
            };
            lblBaslik = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(35, 20),
                Text = "⚽  HAKEM KURULU OTOMASYONU"
            };
            lblAltBaslik = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(186, 220, 204),
                Location = new Point(38, 65),
                Text = "Yerel Lig Hakem, Takım, Maç ve Atama Yönetimi  •  N-Katmanlı Mimari + Stored Procedure"
            };
            pnlHeader.Controls.Add(lblAltBaslik);
            pnlHeader.Controls.Add(lblBaslik);

            pnlTiles = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(40, 30, 40, 20),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true
            };

            pnlTiles.Controls.Add(TileOlustur("👤", "HAKEMLER", "Hakemleri yönet, klasman ve lisans bilgilerini gir.", btnHakemler_Click));
            pnlTiles.Controls.Add(TileOlustur("🛡", "TAKIMLAR", "Kulüpleri ve lig kategorilerini düzenle.", btnTakimlar_Click));
            pnlTiles.Controls.Add(TileOlustur("👟", "FUTBOLCULAR", "Oyuncu kadroları, mevki ve forma numaraları.", btnFutbolcular_Click));
            pnlTiles.Controls.Add(TileOlustur("🏟", "MAÇLAR", "Fikstür, stadyum, tarih ve skor bilgileri.", btnMaclar_Click));
            pnlTiles.Controls.Add(TileOlustur("📋", "HAKEM ATAMALARI", "Maçlara hakem atama ve performans puanı.", btnAtamalar_Click));
            pnlTiles.Controls.Add(TileOlustur("🟥", "KART OLAYLARI", "Sarı/Kırmızı kart kayıtlarını işle.", btnKartlar_Click));

            pnlAltBilgi = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(20, 95, 64)
            };
            lblOgrenci = new Label
            {
                Text = "Ahmet Adnan Damar  •  23010708013  •  BTS304 Veritabanı Yönetim Sistemleri II  •  2025/2026 Bahar",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(30, 17)
            };
            btnCikis = new Button
            {
                Text = "✕  ÇIKIŞ",
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(204, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Size = new Size(110, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(0, 9)
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Click += btnCikis_Click;
            pnlAltBilgi.Controls.Add(lblOgrenci);
            pnlAltBilgi.Controls.Add(btnCikis);
            pnlAltBilgi.Resize += (s, e) =>
            {
                btnCikis.Location = new Point(pnlAltBilgi.Width - btnCikis.Width - 25, 9);
            };

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(960, 640);
            this.Controls.Add(pnlTiles);
            this.Controls.Add(pnlAltBilgi);
            this.Controls.Add(pnlHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.MinimumSize = new Size(880, 580);
            this.Name = "FrmAna";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hakem Kurulu Otomasyonu - Ana Menü";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel TileOlustur(string icon, string baslik, string aciklama, System.EventHandler tikla)
        {
            var pnl = new Panel
            {
                Width = 270,
                Height = 175,
                Margin = new Padding(15),
                BackColor = Color.FromArgb(20, 95, 64),
                Cursor = Cursors.Hand
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 30F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15),
                BackColor = Color.Transparent
            };
            var lblBaslikTile = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(22, 75),
                BackColor = Color.Transparent
            };
            var lblAciklamaTile = new Label
            {
                Text = aciklama,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 240, 230),
                Location = new Point(22, 105),
                Size = new Size(225, 60),
                BackColor = Color.Transparent
            };

            pnl.Controls.Add(lblAciklamaTile);
            pnl.Controls.Add(lblBaslikTile);
            pnl.Controls.Add(lblIcon);

            pnl.Click += tikla;
            lblIcon.Click += tikla;
            lblBaslikTile.Click += tikla;
            lblAciklamaTile.Click += tikla;

            pnl.MouseEnter += Tile_MouseEnter;
            pnl.MouseLeave += Tile_MouseLeave;
            foreach (Control c in pnl.Controls)
            {
                c.MouseEnter += (s, e) => Tile_MouseEnter(pnl, e);
                c.MouseLeave += (s, e) => Tile_MouseLeave(pnl, e);
            }

            return pnl;
        }

        #endregion
    }
}
