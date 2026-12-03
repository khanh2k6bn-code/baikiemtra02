using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLSieuThi.BLL;
using QLSieuThi.DTO;

namespace QLSieuThi.GUI
{
    public class frmProductCatalog : Form
    {
        private readonly SanPhamBLL _bll = new SanPhamBLL();
        private readonly BindingSource _bs = new BindingSource();
        private readonly ErrorProvider _err = new ErrorProvider();

        private TextBox txtMaSP = null!;
        private TextBox txtTenSP = null!;
        private ComboBox cboLoaiSP = null!;
        private TextBox txtDonGia = null!;
        private NumericUpDown numSoLuong = null!;
        private PictureBox picAnh = null!;
        private Label lblThongKe = null!;
        private DataGridView dgvSanPham = null!;

        private string _currentImagePath = "";

        public frmProductCatalog()
        {
            InitializeUI();
            BindData();
        }

        private void InitializeUI()
        {
            Text = "Quản Lý Danh Mục Sản Phẩm (Form Con 1 - Kế thừa Bài 1 & 2)";
            Size = new Size(920, 580);
            Font = new Font("Segoe UI", 9.5f);
            BackColor = UiTheme.Surface;
            _err.ContainerControl = this;

            // Khu vực nhập liệu & hình ảnh phía trên
            var grpInput = new GroupBox
            {
                Text = "Thông tin sản phẩm",
                Dock = DockStyle.Top,
                Height = 205,
                Padding = new Padding(10),
                BackColor = Color.White
            };

            grpInput.Controls.Add(new Label { Text = "Mã SP:", Location = new Point(18, 30), AutoSize = true });
            txtMaSP = new TextBox { Location = new Point(110, 27), Width = 150, ReadOnly = true, BackColor = Color.FromArgb(240, 240, 240) };

            grpInput.Controls.Add(new Label { Text = "Loại SP:", Location = new Point(290, 30), AutoSize = true });
            cboLoaiSP = new ComboBox { Location = new Point(365, 27), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiSP.Items.AddRange(new object[] { "Thực phẩm", "Lương thực", "Hóa mỹ phẩm", "Gia vị", "Đồ uống" });

            grpInput.Controls.Add(new Label { Text = "Tên SP:", Location = new Point(18, 68), AutoSize = true });
            txtTenSP = new TextBox { Location = new Point(110, 65), Width = 435 };

            grpInput.Controls.Add(new Label { Text = "Đơn giá:", Location = new Point(18, 106), AutoSize = true });
            txtDonGia = new TextBox { Location = new Point(110, 103), Width = 150, Text = "0" };

            grpInput.Controls.Add(new Label { Text = "Số lượng tồn:", Location = new Point(290, 106), AutoSize = true });
            numSoLuong = new NumericUpDown { Location = new Point(390, 103), Width = 155, Maximum = 100000, Minimum = 0 };

            // Nút chức năng CRUD & CSV
            var btnAdd = new Button { Text = "Thêm mới", Location = new Point(18, 150), Size = new Size(100, 34) };
            UiTheme.StyleButton(btnAdd, UiTheme.Primary);
            btnAdd.Click += BtnAdd_Click;

            var btnUpdate = new Button { Text = "Cập nhật", Location = new Point(126, 150), Size = new Size(100, 34) };
            UiTheme.StyleButton(btnUpdate, UiTheme.Success);
            btnUpdate.Click += BtnUpdate_Click;

            var btnDelete = new Button { Text = "Xóa", Location = new Point(234, 150), Size = new Size(85, 34) };
            UiTheme.StyleButton(btnDelete, UiTheme.Danger);
            btnDelete.Click += BtnDelete_Click;

            var btnClear = new Button { Text = "Làm mới", Location = new Point(327, 150), Size = new Size(90, 34) };
            UiTheme.StyleButton(btnClear, UiTheme.Secondary);
            btnClear.Click += (s, e) => ClearInputs();

            var btnImport = new Button { Text = "Import CSV", Location = new Point(428, 150), Size = new Size(100, 34) };
            UiTheme.StyleButton(btnImport, Color.FromArgb(0, 131, 143));
            btnImport.Click += BtnImport_Click;

            var btnExport = new Button { Text = "Export CSV", Location = new Point(536, 150), Size = new Size(100, 34) };
            UiTheme.StyleButton(btnExport, Color.FromArgb(106, 27, 154));
            btnExport.Click += BtnExport_Click;

            // PictureBox ảnh đại diện + nút chọn ảnh
            picAnh = new PictureBox
            {
                Location = new Point(665, 24),
                Size = new Size(130, 120),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            var btnChonAnh = new Button { Text = "Chọn ảnh...", Location = new Point(665, 150), Size = new Size(130, 34) };
            UiTheme.StyleButton(btnChonAnh, UiTheme.Secondary);
            btnChonAnh.Click += BtnChonAnh_Click;

            grpInput.Controls.AddRange(new Control[]
            {
                txtMaSP, cboLoaiSP, txtTenSP, txtDonGia, numSoLuong,
                btnAdd, btnUpdate, btnDelete, btnClear, btnImport, btnExport,
                picAnh, btnChonAnh
            });

            // Thanh thống kê nhỏ phía dưới
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 32, BackColor = Color.FromArgb(236, 239, 241), Padding = new Padding(12, 6, 12, 0) };
            lblThongKe = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(38, 50, 56) };
            pnlFooter.Controls.Add(lblThongKe);

            // DataGridView cấu hình thủ công 100% bằng code
            dgvSanPham = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            UiTheme.StyleGrid(dgvSanPham);

            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaSP", HeaderText = "Mã SP", FillWeight = 11 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenSP", HeaderText = "Tên sản phẩm", FillWeight = 28 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiSP", HeaderText = "Loại SP", FillWeight = 16 });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá (VNĐ)", FillWeight = 15, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongTon", HeaderText = "Tồn kho", FillWeight = 10, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThanhTien", HeaderText = "Giá trị (VNĐ)", FillWeight = 15, DefaultCellStyle = { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenFileAnh", HeaderText = "Tệp ảnh", FillWeight = 15 });

            dgvSanPham.SelectionChanged += DgvSanPham_SelectionChanged;

            Controls.Add(dgvSanPham);
            Controls.Add(pnlFooter);
            Controls.Add(grpInput);
        }

        private void BindData()
        {
            var list = _bll.LayDanhSach();
            list.ListChanged += (s, e) => UpdateSummary();
            _bs.DataSource = list;
            dgvSanPham.DataSource = _bs;

            UpdateSummary();
            if (dgvSanPham.Rows.Count > 0)
                PopulateInputsFromCurrent();
            else
                ClearInputs();
        }

        private void DgvSanPham_SelectionChanged(object? sender, EventArgs e)
        {
            PopulateInputsFromCurrent();
        }

        private void PopulateInputsFromCurrent()
        {
            if (_bs.Current is not SanPhamDTO sp) return;

            _err.Clear();
            txtMaSP.Text = sp.MaSP;
            txtTenSP.Text = sp.TenSP;
            cboLoaiSP.SelectedItem = sp.LoaiSP;
            txtDonGia.Text = sp.DonGia.ToString("0.##");
            numSoLuong.Value = Math.Clamp(sp.SoLuongTon, (int)numSoLuong.Minimum, (int)numSoLuong.Maximum);
            _currentImagePath = sp.DuongDanAnh;
            LoadPreviewImage(_currentImagePath);
        }

        private void ClearInputs()
        {
            _err.Clear();
            txtMaSP.Text = _bll.TaoMaMoi();
            txtTenSP.Clear();
            cboLoaiSP.SelectedIndex = 0;
            txtDonGia.Text = "0";
            numSoLuong.Value = 0;
            _currentImagePath = "";
            LoadPreviewImage("");
            txtTenSP.Focus();
        }

        private bool ValidateInputs(out decimal donGia)
        {
            _err.Clear();
            bool valid = true;
            donGia = 0;

            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                _err.SetError(txtTenSP, "Tên sản phẩm không được để trống.");
                valid = false;
            }
            if (cboLoaiSP.SelectedItem == null)
            {
                _err.SetError(cboLoaiSP, "Vui lòng chọn loại sản phẩm.");
                valid = false;
            }
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out donGia) || donGia < 0)
            {
                _err.SetError(txtDonGia, "Đơn giá phải là số hợp lệ >= 0.");
                valid = false;
            }
            return valid;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal donGia)) return;

            var sp = new SanPhamDTO
            {
                MaSP = _bll.TaoMaMoi(),
                TenSP = txtTenSP.Text.Trim(),
                LoaiSP = cboLoaiSP.SelectedItem!.ToString()!,
                DonGia = donGia,
                SoLuongTon = (int)numSoLuong.Value,
                DuongDanAnh = _currentImagePath
            };

            _bll.ThemSanPham(sp);
            _bs.Position = _bs.Count - 1;
            UpdateSummary();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bs.Current is not SanPhamDTO sp) return;
            if (!ValidateInputs(out decimal donGia)) return;

            sp.TenSP = txtTenSP.Text.Trim();
            sp.LoaiSP = cboLoaiSP.SelectedItem!.ToString()!;
            sp.DonGia = donGia;
            sp.SoLuongTon = (int)numSoLuong.Value;
            sp.DuongDanAnh = _currentImagePath;

            UpdateSummary();
            MessageBox.Show("Đã cập nhật thông tin sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bs.Current is not SanPhamDTO sp) return;

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm "{sp.TenSP}" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _bll.XoaSanPham(sp);
                UpdateSummary();
            }
        }

        private void BtnChonAnh_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện sản phẩm",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _currentImagePath = ofd.FileName;
                LoadPreviewImage(_currentImagePath);
            }
        }

        private void LoadPreviewImage(string path)
        {
            if (picAnh.Image != null)
            {
                var old = picAnh.Image;
                picAnh.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    using var fs = new FileStream(path, FileMode.Open, FileAccess.Read);
                    picAnh.Image = Image.FromStream(fs);
                }
                catch
                {
                    picAnh.Image = null;
                }
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách sản phẩm ra CSV",
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"DanhMucSanPham_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _bll.XuatCsv(sfd.FileName);
                    MessageBox.Show($"Đã xuất CSV thành công:
{sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi xuất CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnImport_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Nhập danh sách sản phẩm từ CSV",
                Filter = "CSV File (*.csv)|*.csv"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int count = _bll.NhapCsv(ofd.FileName);
                    UpdateSummary();
                    MessageBox.Show($"Đã nạp thành công {count} sản phẩm từ tệp CSV.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi đọc tệp CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateSummary()
        {
            var (matHang, soLuong, giaTri) = _bll.ThongKeKho();
            lblThongKe.Text = $"Tổng mặt hàng: {matHang}   |   Tổng số lượng tồn: {soLuong:N0}   |   Tổng giá trị kho: {giaTri:N0} VNĐ";
        }
    }
}
