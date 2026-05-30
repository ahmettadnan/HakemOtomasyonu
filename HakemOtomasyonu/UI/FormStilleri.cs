using System.Drawing;
using System.Windows.Forms;

namespace HakemOtomasyonu.UI
{
    // Tüm formlarda kullanılan ortak renkler ve yardımcı stil ayarları.
    // Tek noktadan değiştirip tüm uygulamanın kurumsal kimliğini koruyoruz.
    internal static class FormStilleri
    {
        public static readonly Color KoyuYesil = Color.FromArgb(20, 95, 64);
        public static readonly Color AcikYesil = Color.FromArgb(34, 140, 90);
        public static readonly Color Turuncu = Color.FromArgb(232, 155, 40);
        public static readonly Color Kirmizi = Color.FromArgb(204, 70, 70);
        public static readonly Color Mavi = Color.FromArgb(40, 110, 180);
        public static readonly Color Gri = Color.FromArgb(110, 120, 135);
        public static readonly Color ArkaPlan = Color.FromArgb(245, 247, 250);
        public static readonly Color KartArkaPlani = Color.White;
        public static readonly Color VurguArkaPlan = Color.FromArgb(232, 244, 238);

        public static readonly Font BaslikFont = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        public static readonly Font AltBaslikFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font GenelFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font ButonFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);

        public static void IzgarayiBicimlendir(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(230, 235, 240);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.RowTemplate.Height = 34;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = KoyuYesil;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = KoyuYesil;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = ButonFont;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgv.DefaultCellStyle.Font = GenelFont;
            dgv.DefaultCellStyle.SelectionBackColor = VurguArkaPlan;
            dgv.DefaultCellStyle.SelectionForeColor = KoyuYesil;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        public static Button BicimlendirilmisButon(string metin, Color renk)
        {
            var btn = new Button
            {
                Text = metin,
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = ButonFont,
                Cursor = Cursors.Hand,
                Height = 42
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
