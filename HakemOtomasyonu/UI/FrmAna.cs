using System;
using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
        }

        private void TileTikla(Form form)
        {
            form.StartPosition = FormStartPosition.CenterParent;
            form.ShowDialog(this);
        }

        private void btnHakemler_Click(object sender, EventArgs e) => TileTikla(new FrmHakemler());
        private void btnTakimlar_Click(object sender, EventArgs e) => TileTikla(new FrmTakimlar());
        private void btnFutbolcular_Click(object sender, EventArgs e) => TileTikla(new FrmFutbolcular());
        private void btnMaclar_Click(object sender, EventArgs e) => TileTikla(new FrmMaclar());
        private void btnAtamalar_Click(object sender, EventArgs e) => TileTikla(new FrmHakemAtamalari());
        private void btnKartlar_Click(object sender, EventArgs e) => TileTikla(new FrmKartOlaylari());

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Çağrılabilir hover efekti — tile'ların elle elle aydınlanmasını sağlar.
        private void Tile_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Panel pnl) pnl.BackColor = Color.FromArgb(34, 140, 90);
        }

        private void Tile_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Panel pnl) pnl.BackColor = Color.FromArgb(20, 95, 64);
        }
    }
}
