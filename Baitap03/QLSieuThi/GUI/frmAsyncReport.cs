using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLSieuThi.BLL;
using QLSieuThi.DTO;

namespace QLSieuThi.GUI
{
    public class frmAsyncReport : Form
    {
        private readonly BaoCaoBLL _bll = new BaoCaoBLL();
        private readonly BindingList<DonHangRealtimeDTO> _realtimeLogs = new BindingList<DonHangRealtimeDTO>();

        private CancellationTokenSource? _reportCts;
        private CancellationTokenSource? _syncCts;

        private Button btnTaiBaoCao = null!;
        private Button btnHuyTai = null!;
        private Button btnBatTatDongBo = null!;
        private Label lblTongDoanhThu = null!;
        private Label lblDongBoInfo = null!;
        private DataGridView dgvBaoCao = null!;
        private DataGridView dgvRealtime = null!;

        public frmAsyncReport()
        {
            InitializeUI();
            FormClosing += FrmAsyncReport_FormClosing;
        }

        private void InitializeUI()
        {
            Text = "Báo Cáo Thống Kê (Async/Await) & Đồng Bộ Thời Gian Thực (Safe Cross-Thread)";
            Size = new Size(940, 580);
            Font = new Font("Segoe UI", 9.5f);
            BackColor = UiTheme.Surface;

            // Thanh điều khiển trên cùng
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            btnTaiBaoCao = new Button
            {
                Text = "Tải Báo Cáo Doanh Thu (4 giây)",
                Location = new Point(15, 14),
                Size = new Size(245, 38)
            };
            UiTheme.StyleButton(btnTaiBaoCao, UiTheme.Primary);
            btnTaiBaoCao.Click += BtnTaiBaoCao_Click;

            btnHuyTai = new Button
            {
                Text = "Hủy tải",
                Location = new Point(270, 14),
                Size = new Size(95, 38),
                Enabled = false
            };
            UiTheme.StyleButton(btnHuyTai, UiTheme.Secondary);
            btnHuyTai.Click += (s, e) => _reportCts?.Cancel();

            btnBatTatDongBo = new Button
            {
                Text = "Bật Đồng Bộ Nền (2s/lần)",
                Location = new Point(385, 14),
                Size = new Size(220, 38)
            };
            UiTheme.StyleButton(btnBatTatDongBo, UiTheme.Success);
            btnBatTatDongBo.Click += BtnBatTatDongBo_Click;

            lblTongDoanhThu = new Label
            {
                Text = "Tổng doanh thu: Chưa tải dữ liệu",
                Location = new Point(15, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UiTheme.Primary
            };

            lblDongBoInfo = new Label
            {
                Text = "Đồng bộ Realtime: Đang dừng",
                Location = new Point(385, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = UiTheme.Success
            };

            pnlTop.Controls.AddRange(new Control[]
            {
                btnTaiBaoCao, btnHuyTai, btnBatTatDongBo, lblTongDoanhThu, lblDongBoInfo
            });

            // SplitContainer chia 2 khu vực: Trái (Scenario B - Báo cáo) | Phải (Scenario C - Đồng bộ nền)
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 520,
                Padding = new Padding(8)
            };

            // Bảng Báo cáo Doanh thu
            var grpBaoCao = new GroupBox { Text = "Scenario B: Báo cáo Doanh thu (Async/Await + Task.Run)", Dock = DockStyle.Fill, Padding = new Padding(6) };
            dgvBaoCao = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UiTheme.StyleGrid(dgvBaoCao);
            dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBaoCao", HeaderText = "Mã BC", FillWeight = 15 });
            dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NhomHang", HeaderText = "Nhóm hàng", FillWeight = 24 });
            dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoDonHang", HeaderText = "Số đơn", FillWeight = 14, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SanPhamDaBan", HeaderText = "SL bán", FillWeight = 14, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TongDoanhThu", HeaderText = "Doanh thu (VNĐ)", FillWeight = 23, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvBaoCao.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiDiemTongHop", HeaderText = "Lúc", FillWeight = 16, DefaultCellStyle = { Format = "HH:mm:ss" } });
            grpBaoCao.Controls.Add(dgvBaoCao);

            // Bảng Log Đồng bộ Realtime
            var grpRealtime = new GroupBox { Text = "Scenario C: Đồng bộ Realtime mỗi 2 giây (this.Invoke)", Dock = DockStyle.Fill, Padding = new Padding(6) };
            dgvRealtime = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DataSource = _realtimeLogs
            };
            UiTheme.StyleGrid(dgvRealtime);
            dgvRealtime.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGian", HeaderText = "Giờ", FillWeight = 18 });
            dgvRealtime.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaDon", HeaderText = "Mã gói", FillWeight = 22 });
            dgvRealtime.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongDonMoi", HeaderText = "+Đơn", FillWeight = 15, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvRealtime.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TyGiaUSD", HeaderText = "USD (VNĐ)", FillWeight = 22, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvRealtime.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", FillWeight = 23 });
            grpRealtime.Controls.Add(dgvRealtime);

            split.Panel1.Controls.Add(grpBaoCao);
            split.Panel2.Controls.Add(grpRealtime);

            Controls.Add(split);
            Controls.Add(pnlTop);
        }

        // =========================================================================
        // SCENARIO B: Tải dữ liệu bất đồng bộ (async / await + Task.Run)
        // =========================================================================
        private async void BtnTaiBaoCao_Click(object? sender, EventArgs e)
        {
            btnTaiBaoCao.Enabled = false;
            btnHuyTai.Enabled = true;
            _reportCts = new CancellationTokenSource();

            var mainForm = MdiParent as frmMain;
            mainForm?.CapNhatTrangThaiSafe(true, "Đang tải báo cáo doanh thu nặng từ hệ thống (4 giây)...", 0);

            var progress = new Progress<int>(percent =>
            {
                mainForm?.CapNhatTrangThaiSafe(true, $"Đang tổng hợp báo cáo doanh thu... ({percent}%)", percent);
            });

            try
            {
                // Chạy trên Background Thread, UI Thread vẫn tương tác bình thường
                var result = await _bll.TaiBaoCaoDoanhThuAsync(progress, _reportCts.Token);

                dgvBaoCao.DataSource = result;
                decimal tong = result.Sum(x => x.TongDoanhThu);
                lblTongDoanhThu.Text = $"Tổng doanh thu: {tong:N0} VNĐ (Cập nhật: {DateTime.Now:HH:mm:ss})";

                mainForm?.CapNhatTrangThaiSafe(false, $"Đã tải xong báo cáo doanh thu lúc {DateTime.Now:HH:mm:ss}");
            }
            catch (OperationCanceledException)
            {
                mainForm?.CapNhatTrangThaiSafe(false, "Người dùng đã hủy quá trình tải báo cáo.");
            }
            catch (Exception ex)
            {
                mainForm?.CapNhatTrangThaiSafe(false, "Lỗi khi tải báo cáo.");
                MessageBox.Show($"Không thể tải báo cáo:
{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTaiBaoCao.Enabled = true;
                btnHuyTai.Enabled = false;
                _reportCts?.Dispose();
                _reportCts = null;
            }
        }

        // =========================================================================
        // SCENARIO C: Cập nhật UI an toàn từ Background Thread (Safe Cross-Thread)
        // =========================================================================
        private void BtnBatTatDongBo_Click(object? sender, EventArgs e)
        {
            if (_syncCts == null)
            {
                _syncCts = new CancellationTokenSource();
                btnBatTatDongBo.Text = "Dừng Đồng Bộ Nền";
                btnBatTatDongBo.BackColor = UiTheme.Danger;

                ChayTienTrinhDongBoNgam(_syncCts.Token);
            }
            else
            {
                _syncCts.Cancel();
                _syncCts.Dispose();
                _syncCts = null;

                btnBatTatDongBo.Text = "Bật Đồng Bộ Nền (2s/lần)";
                btnBatTatDongBo.BackColor = UiTheme.Success;
                lblDongBoInfo.Text = "Đồng bộ Realtime: Đã dừng";
            }
        }

        private void ChayTienTrinhDongBoNgam(CancellationToken token)
        {
            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    // 1. Giả lập lấy dữ liệu từ Thread phụ
                    var duLieuMoi = _bll.LayDuLieuDongBoRealtime();

                    // 2. Bắt buộc kiểm tra InvokeRequired & dùng this.Invoke() về UI Thread
                    CapNhatGiaoDienAnToan(duLieuMoi);

                    try
                    {
                        await Task.Delay(2000, token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        private void CapNhatGiaoDienAnToan(DonHangRealtimeDTO item)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
            {
                Invoke(new Action(() => CapNhatGiaoDienAnToan(item)));
                return;
            }

            // Đang chạy trên UI Thread -> Cập nhật Label, DataGridView & StatusStrip an toàn
            lblDongBoInfo.Text = $"Realtime [{item.ThoiGian}]: +{item.SoLuongDonMoi} đơn mới | USD = {item.TyGiaUSD:N0} VNĐ";
            _realtimeLogs.Insert(0, item);

            // Giới hạn tối đa 40 dòng log gần nhất
            while (_realtimeLogs.Count > 40)
                _realtimeLogs.RemoveAt(_realtimeLogs.Count - 1);

            if (MdiParent is frmMain mainForm && _reportCts == null)
            {
                mainForm.CapNhatTrangThaiSafe(false, $"[Đồng bộ nền] +{item.SoLuongDonMoi} đơn mới lúc {item.ThoiGian} (USD: {item.TyGiaUSD:N0} VNĐ)");
            }
        }

        private void FrmAsyncReport_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _reportCts?.Cancel();
            _syncCts?.Cancel();
        }
    }
}
