using System;
using System.Drawing;
using System.Windows.Forms;
using QLThietBiDienTu.BUS;
using QLThietBiDienTu.DTO;

namespace QLThietBiDienTu.GUI
{
    public class frmDeviceManager : Form
    {
        private readonly DeviceBUS _deviceBus = new DeviceBUS();
        private readonly BindingSource _bindingSource = new BindingSource();
        private readonly ErrorProvider _errorProvider = new ErrorProvider();

        // Các Control đặt tên chính xác theo yêu cầu đề bài
        private TextBox txtDeviceId = null!;
        private TextBox txtDeviceName = null!;
        private ComboBox cboCategory = null!;
        private TextBox txtPrice = null!;
        private NumericUpDown numQuantity = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private DataGridView dgvDevices = null!;

        public frmDeviceManager()
        {
            BuildUi();
            ConfigureDataGridView();
            LoadDataAndBind();
            WireEvents();
        }

        // 1. Dựng toàn bộ giao diện hoàn toàn bằng code
        private void BuildUi()
        {
            Name = nameof(frmDeviceManager);
            Text = "Quản lý danh mục thiết bị điện tử";
            Size = new Size(960, 620);
            MinimumSize = new Size(860, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.LightBg;
            Font = UiTheme.FontBody;

            _errorProvider.ContainerControl = this;
            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            // Thanh tiêu đề trên cùng
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = UiTheme.PrimaryBlue,
                Padding = new Padding(16, 0, 16, 0)
            };
            var lblHeader = new Label
            {
                Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = UiTheme.FontTitle,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblHeader);

            // Bố cục chính 3 phần: Khu vực nhập liệu | Khu vực nút | Khu vực hiển thị Grid
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 1,
                RowCount = 3
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // --- Khu vực nhập liệu (Group Input) ---
            var grpInput = new GroupBox
            {
                Text = "Thông tin thiết bị",
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardWhite,
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.PrimaryBlue,
                AutoSize = true,
                Padding = new Padding(14, 12, 14, 12)
            };

            var inputGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 4,
                RowCount = 3
            };
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            txtDeviceId = new TextBox
            {
                Name = "txtDeviceId",
                ReadOnly = true,
                BackColor = Color.FromArgb(238, 241, 245),
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 28, 6)
            };

            txtDeviceName = new TextBox
            {
                Name = "txtDeviceName",
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 28, 6)
            };

            cboCategory = new ComboBox
            {
                Name = "cboCategory",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 28, 6)
            };
            cboCategory.Items.AddRange(_deviceBus.GetCategories());

            txtPrice = new TextBox
            {
                Name = "txtPrice",
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 28, 6)
            };

            numQuantity = new NumericUpDown
            {
                Name = "numQuantity",
                Minimum = 0,
                Maximum = 100000,
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 28, 6)
            };

            inputGrid.Controls.Add(CreateFieldLabel("Mã thiết bị:"), 0, 0);
            inputGrid.Controls.Add(txtDeviceId, 1, 0);
            inputGrid.Controls.Add(CreateFieldLabel("Loại thiết bị:"), 2, 0);
            inputGrid.Controls.Add(cboCategory, 3, 0);

            inputGrid.Controls.Add(CreateFieldLabel("Tên thiết bị:"), 0, 1);
            inputGrid.Controls.Add(txtDeviceName, 1, 1);
            inputGrid.Controls.Add(CreateFieldLabel("Đơn giá (VNĐ):"), 2, 1);
            inputGrid.Controls.Add(txtPrice, 3, 1);

            inputGrid.Controls.Add(CreateFieldLabel("Số lượng tồn:"), 0, 2);
            inputGrid.Controls.Add(numQuantity, 1, 2);

            // Chừa khoảng trống bên phải ô nhập để hiển thị icon ErrorProvider
            _errorProvider.SetIconPadding(txtDeviceName, 4);
            _errorProvider.SetIconPadding(cboCategory, 4);
            _errorProvider.SetIconPadding(txtPrice, 4);

            grpInput.Controls.Add(inputGrid);

            // --- Khu vực chức năng (Buttons) ---
            var pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 10, 0, 10)
            };

            btnAdd = UiTheme.CreateButton("btnAdd", "Thêm mới", UiTheme.SuccessGreen);
            btnUpdate = UiTheme.CreateButton("btnUpdate", "Cập nhật", UiTheme.AccentBlue);
            btnDelete = UiTheme.CreateButton("btnDelete", "Xóa", UiTheme.DangerRed);
            btnClear = UiTheme.CreateButton("btnClear", "Làm mới / Hủy", UiTheme.SecondaryGray, 145);

            pnlButtons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // --- Khu vực hiển thị (DataGridView) ---
            dgvDevices = new DataGridView
            {
                Name = "dgvDevices",
                Dock = DockStyle.Fill
            };
            UiTheme.StyleGrid(dgvDevices);

            mainLayout.Controls.Add(grpInput, 0, 0);
            mainLayout.Controls.Add(pnlButtons, 0, 1);
            mainLayout.Controls.Add(dgvDevices, 0, 2);

            Controls.Add(mainLayout);
            Controls.Add(pnlHeader);
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = UiTheme.FontBody,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        // 2. Cấu hình cột thủ công hoàn toàn bằng code (AutoGenerateColumns = false)
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.Columns.Clear();

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã TB",
                DataPropertyName = nameof(DeviceDTO.DeviceId),
                FillWeight = 12
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = nameof(DeviceDTO.DeviceName),
                FillWeight = 36
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = nameof(DeviceDTO.Category),
                FillWeight = 20
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = nameof(DeviceDTO.Price),
                FillWeight = 20
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDevices.Columns.Add(colPrice);

            var colQty = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = nameof(DeviceDTO.Quantity),
                FillWeight = 12
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDevices.Columns.Add(colQty);
        }

        // 3. Ràng buộc danh sách qua BindingSource & BindingList<T>
        private void LoadDataAndBind()
        {
            _bindingSource.DataSource = _deviceBus.GetAllDevices();
            dgvDevices.DataSource = _bindingSource;

            // DataSourceUpdateMode.Never: chọn dòng trên Grid lập tức đổ ngược lên Control,
            // nhưng khi người dùng sửa ô nhập để Thêm mới sẽ không ghi đè nhầm dòng đang chọn
            txtDeviceId.DataBindings.Add("Text", _bindingSource, nameof(DeviceDTO.DeviceId), true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, nameof(DeviceDTO.DeviceName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(DeviceDTO.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(DeviceDTO.Price), true, DataSourceUpdateMode.Never, "0", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(DeviceDTO.Quantity), true, DataSourceUpdateMode.Never);
        }

        private void WireEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            // Khi click lại chính dòng đang chọn sau khi bấm Làm mới, đổ ngược lại dữ liệu lên Control
            dgvDevices.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    _errorProvider.Clear();
                    _bindingSource.ResetCurrentItem();
                }
            };
        }

        // 4. Kiểm tra hợp lệ dữ liệu đầu vào bằng ErrorProvider
        private bool ValidateInput(out decimal validPrice)
        {
            _errorProvider.Clear();
            bool isValid = true;
            validPrice = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                _errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem == null)
            {
                _errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out validPrice) || validPrice < 0)
            {
                _errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        // Thêm mới: thêm vào BindingList<T> -> hiển thị ngay trên DataGridView
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            try
            {
                var added = _deviceBus.AddDevice(
                    txtDeviceName.Text,
                    cboCategory.SelectedItem!.ToString()!,
                    price,
                    (int)numQuantity.Value);

                _bindingSource.Position = _bindingSource.IndexOf(added);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cập nhật: đồng bộ thông tin xuống đối tượng đang chọn -> tự động cập nhật trên Grid
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not DeviceDTO currentDevice)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần cập nhật.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            try
            {
                _deviceBus.UpdateDevice(
                    currentDevice,
                    txtDeviceName.Text,
                    cboCategory.SelectedItem!.ToString()!,
                    price,
                    (int)numQuantity.Value);

                _bindingSource.ResetCurrentItem();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa: hiển thị MessageBox xác nhận Yes/No trước khi xóa
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not DeviceDTO currentDevice)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị \"{currentDevice.DeviceName}\"?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            _deviceBus.DeleteDevice(currentDevice);

            if (_bindingSource.Count == 0)
            {
                ClearInputs();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            _errorProvider.Clear();
            txtDeviceId.Clear();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }
    }
}
