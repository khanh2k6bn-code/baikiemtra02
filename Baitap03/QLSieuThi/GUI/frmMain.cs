using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLSieuThi.GUI
{
    public class frmMain : Form
    {
        private MenuStrip menuStrip = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblNguoiDung = null!;
        private ToolStripStatusLabel lblTrangThai = null!;
        private ToolStripStatusLabel lblThoiGian = null!;
        private ToolStripProgressBar prgTienTrinh = null!;
        private System.Windows.Forms.Timer tmrClock = null!;

        private string _currentUser = "Admin (Quản trị viên)";

        public frmMain()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text = "Hệ Thống MDI Quản Lý Siêu Thị & Đồng Bộ Dữ Liệu Bất Đồng Bộ";
            Size = new Size(1220, 760);
            MinimumSize = new Size(960, 620);
            StartPosition = FormStartPosition.CenterScreen;
            IsMdiContainer = true;
            Font = new Font("Segoe UI", 9.5f);

            // 1. MenuStrip hệ thống điều hướng
            menuStrip = new MenuStrip();

            // Hệ thống
            var mnuHeThong = new ToolStripMenuItem("Hệ thống");
            var mnuDangXuat = new ToolStripMenuItem("Đăng xuất", null, MnuDangXuat_Click);
            var mnuThoat = new ToolStripMenuItem("Thoát", null, (s, e) => Close())
            {
                ShortcutKeys = Keys.Alt | Keys.F4
            };
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuDangXuat,
                new ToolStripSeparator(),
                mnuThoat
            });

            // Danh mục
            var mnuDanhMuc = new ToolStripMenuItem("Danh mục");
            var mnuQLSanPham = new ToolStripMenuItem("Quản lý Sản phẩm", null, (s, e) => OpenChildForm<frmProductCatalog>())
            {
                ShortcutKeys = Keys.Control | Keys.P
            };
            var mnuQLNhapXuat = new ToolStripMenuItem("Quản lý Nhập xuất", null, (s, e) =>
            {
                OpenChildForm<frmProductCatalog>();
                CapNhatTrangThaiSafe(false, "Đang mở phân hệ Quản lý Sản phẩm & Nhập/Xuất CSV");
            });
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuQLSanPham, mnuQLNhapXuat });

            // Báo cáo
            var mnuBaoCao = new ToolStripMenuItem("Báo cáo");
            var mnuThongKeDoanhThu = new ToolStripMenuItem("Thống kê Doanh thu (Async & Realtime Sync)", null, (s, e) => OpenChildForm<frmAsyncReport>())
            {
                ShortcutKeys = Keys.Control | Keys.R
            };
            mnuBaoCao.DropDownItems.Add(mnuThongKeDoanhThu);

            // Cửa sổ (MDI Layout)
            var mnuCuaSo = new ToolStripMenuItem("Cửa sổ");
            mnuCuaSo.DropDownItems.Add("Cascade", null, (s, e) => LayoutMdi(MdiLayout.Cascade));
            mnuCuaSo.DropDownItems.Add("Tile Horizontal", null, (s, e) => LayoutMdi(MdiLayout.TileHorizontal));
            mnuCuaSo.DropDownItems.Add("Tile Vertical", null, (s, e) => LayoutMdi(MdiLayout.TileVertical));
            mnuCuaSo.DropDownItems.Add(new ToolStripSeparator());
            mnuCuaSo.DropDownItems.Add("Đóng tất cả cửa sổ con", null, (s, e) =>
            {
                foreach (var child in MdiChildren) child.Close();
            });

            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuBaoCao, mnuCuaSo });
            menuStrip.MdiWindowListItem = mnuCuaSo;
            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);

            // 2. StatusStrip dùng chung (User + Trạng thái + ProgressBar + Đồng hồ)
            statusStrip = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel($"Người dùng: {_currentUser}")
            {
                BorderSides = ToolStripStatusLabelBorderSides.Right,
                Padding = new Padding(4, 0, 10, 0)
            };
            lblTrangThai = new ToolStripStatusLabel("Sẵn sàng")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            prgTienTrinh = new ToolStripProgressBar
            {
                Size = new Size(180, 16),
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Visible = false
            };
            lblThoiGian = new ToolStripStatusLabel(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
            {
                BorderSides = ToolStripStatusLabelBorderSides.Left,
                Padding = new Padding(10, 0, 4, 0)
            };

            statusStrip.Items.AddRange(new ToolStripItem[]
            {
                lblNguoiDung, lblTrangThai, prgTienTrinh, lblThoiGian
            });
            Controls.Add(statusStrip);

            // Đồng hồ thời gian thực
            tmrClock = new System.Windows.Forms.Timer { Interval = 1000 };
            tmrClock.Tick += (s, e) => lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            tmrClock.Start();

            // Xác nhận khi đóng ứng dụng
            FormClosing += (s, e) =>
            {
                var confirm = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát Hệ thống Quản lý Siêu thị không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    tmrClock.Stop();
                }
            };
        }

        private void MnuDangXuat_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn muốn đăng xuất khỏi tài khoản hiện tại?",
                "Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                foreach (var child in MdiChildren) child.Close();
                _currentUser = "Khách (Đã đăng xuất)";
                lblNguoiDung.Text = $"Người dùng: {_currentUser}";
                lblTrangThai.Text = "Đã đăng xuất phiên làm việc.";
            }
        }

        /// <summary>
        /// Scenario A: Kiến trúc điều hướng MDI - Nếu Form con đã mở thì Activate(), chưa mở thì tạo mới & gán MdiParent.
        /// </summary>
        private void OpenChildForm<T>() where T : Form, new()
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    if (child.WindowState == FormWindowState.Minimized)
                        child.WindowState = FormWindowState.Normal;
                    child.Activate();
                    return;
                }
            }

            var newForm = new T
            {
                MdiParent = this
            };
            newForm.Show();
        }

        /// <summary>
        /// Thread-Safe helper cho các Form con điều khiển ProgressBar và StatusStrip của Form Cha.
        /// </summary>
        public void CapNhatTrangThaiSafe(bool dangTai, string thongBao, int? phanTram = null)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                Invoke(new Action(() => CapNhatTrangThaiSafe(dangTai, thongBao, phanTram)));
                return;
            }

            lblTrangThai.Text = thongBao;
            prgTienTrinh.Visible = dangTai;

            if (dangTai)
            {
                if (phanTram.HasValue)
                {
                    prgTienTrinh.Style = ProgressBarStyle.Continuous;
                    prgTienTrinh.Value = Math.Clamp(phanTram.Value, 0, 100);
                }
                else
                {
                    prgTienTrinh.Style = ProgressBarStyle.Marquee;
                    prgTienTrinh.MarqueeAnimationSpeed = 30;
                }
            }
            else
            {
                prgTienTrinh.Value = 0;
            }
        }
    }
}
