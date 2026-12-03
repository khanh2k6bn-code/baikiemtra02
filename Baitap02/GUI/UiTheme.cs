using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLKhoHang.GUI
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
        public static readonly Color MutedBorder = Color.FromArgb(210, 216, 224);

        public static Font FontTitle => new Font("Segoe UI", 13.5F, FontStyle.Bold);
        public static Font FontBody => new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font FontBold => new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static Font FontSmall => new Font("Segoe UI", 8.5F, FontStyle.Regular);

        public static Button CreateButton(string name, string text, Color backColor, int width = 128, int height = 34)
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
                Margin = new Padding(0, 0, 8, 0)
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

        /// <summary>
        /// Tạo icon vector (18x18) cho ToolStrip/MenuStrip hoàn toàn bằng code, không phụ thuộc file ảnh ngoài.
        /// </summary>
        public static Bitmap CreateToolIcon(string iconKind)
        {
            var bmp = new Bitmap(18, 18);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            switch (iconKind)
            {
                case "open":
                    using (var brush = new SolidBrush(Color.FromArgb(234, 179, 8)))
                    using (var pen = new Pen(Color.FromArgb(161, 98, 7), 1.4F))
                    {
                        g.FillRectangle(brush, 2, 5, 14, 10);
                        g.FillRectangle(brush, 2, 3, 6, 3);
                        g.DrawRectangle(pen, 2, 5, 14, 10);
                    }
                    break;

                case "save":
                    using (var brush = new SolidBrush(AccentBlue))
                    using (var white = new SolidBrush(Color.White))
                    {
                        g.FillRectangle(brush, 2, 2, 14, 14);
                        g.FillRectangle(white, 5, 2, 8, 5);
                        g.FillRectangle(white, 4, 10, 10, 5);
                    }
                    break;

                case "import":
                    using (var pen = new Pen(SuccessGreen, 2.2F))
                    {
                        g.DrawLine(pen, 9, 2, 9, 12);
                        g.DrawLine(pen, 5, 8, 9, 12);
                        g.DrawLine(pen, 13, 8, 9, 12);
                        g.DrawLine(pen, 3, 15, 15, 15);
                    }
                    break;

                case "export":
                    using (var pen = new Pen(PrimaryBlue, 2.2F))
                    {
                        g.DrawLine(pen, 9, 12, 9, 2);
                        g.DrawLine(pen, 5, 6, 9, 2);
                        g.DrawLine(pen, 13, 6, 9, 2);
                        g.DrawLine(pen, 3, 15, 15, 15);
                    }
                    break;

                case "exit":
                    using (var pen = new Pen(DangerRed, 2.2F))
                    {
                        g.DrawLine(pen, 4, 4, 14, 14);
                        g.DrawLine(pen, 14, 4, 4, 14);
                    }
                    break;
            }

            return bmp;
        }

        /// <summary>
        /// Tạo ảnh giữ chỗ cho PictureBox khi sản phẩm chưa có ảnh đại diện.
        /// </summary>
        public static Bitmap CreatePlaceholderImage(string caption = "Chưa có ảnh")
        {
            var bmp = new Bitmap(220, 160);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(245, 247, 250));

            using var borderPen = new Pen(MutedBorder, 1.5F) { DashStyle = DashStyle.Dash };
            g.DrawRectangle(borderPen, 8, 8, bmp.Width - 17, bmp.Height - 17);

            using var iconPen = new Pen(Color.FromArgb(148, 163, 184), 2F);
            g.DrawRectangle(iconPen, 82, 40, 56, 42);
            g.DrawEllipse(iconPen, 92, 48, 10, 10);
            g.DrawLines(iconPen, new[]
            {
                new Point(84, 78),
                new Point(100, 62),
                new Point(112, 72),
                new Point(124, 56),
                new Point(136, 78)
            });

            using var textBrush = new SolidBrush(SecondaryGray);
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(caption, FontSmall, textBrush, new RectangleF(10, 96, bmp.Width - 20, 44), sf);

            return bmp;
        }
    }
}
