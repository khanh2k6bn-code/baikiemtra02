using System.Drawing;
using System.Windows.Forms;

namespace QLThietBiDienTu.GUI
{
    public static class UiTheme
    {
        public static readonly Color PrimaryBlue = Color.FromArgb(0, 51, 153);
        public static readonly Color AccentBlue = Color.FromArgb(0, 82, 204);
        public static readonly Color LightBg = Color.FromArgb(244, 246, 249);
        public static readonly Color CardWhite = Color.White;
        public static readonly Color SuccessGreen = Color.FromArgb(25, 135, 84);
        public static readonly Color DangerRed = Color.FromArgb(220, 53, 69);
        public static readonly Color SecondaryGray = Color.FromArgb(108, 117, 125);
        public static readonly Color TextDark = Color.FromArgb(33, 37, 41);

        public static Font FontTitle => new Font("Segoe UI", 14F, FontStyle.Bold);
        public static Font FontBody => new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font FontBold => new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static Button CreateButton(string name, string text, Color backColor, int width = 135, int height = 36)
        {
            var btn = new Button
            {
                Name = name,
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FontBold,
                Width = width,
                Height = height,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersHeight = 36;
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 236, 255);
            dgv.DefaultCellStyle.SelectionForeColor = PrimaryBlue;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            dgv.RowTemplate.Height = 32;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
