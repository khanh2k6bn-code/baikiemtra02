using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLKhoHang.BUS;
using QLKhoHang.DTO;

namespace QLKhoHang.GUI
{
    public class frmInventoryManager : Form
    {
        private readonly ProductBUS _productBus = new ProductBUS();
        private readonly BindingSource _bindingSource = new BindingSource();
        private readonly ErrorProvider _errorProvider = new ErrorProvider();
        private readonly System.Windows.Forms.Timer _clockTimer = new System.Windows.Forms.Timer();

        // Thanh điều khiển: MenuStrip, ToolStrip, StatusStrip
        private MenuStrip menuStrip = null!;
        private ToolStrip toolStrip = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblTotalProducts = null!;
        private ToolStripStatusLabel lblTotalValue = null!;
        private ToolStripStatusLabel lblClock = null!;

        // Khu vực nhập liệu & Hình ảnh
        private TextBox txtProductId = null!;
        private TextBox txtProductName = null!;
        private ComboBox cboCategory = null!;
        private TextBox txtPrice = null!;
        private NumericUpDown numQuantity = null!;
        private TextBox txtImagePath = null!;
        private PictureBox picProductImage = null!;
        private Button btnChooseImage = null!;
        private Button btnRemoveImage = null!;

        // Khu vực nút chức năng CRUD
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        // Khu vực hiển thị DataGridView
        private DataGridView dgvProducts = null!;

        public frmInventoryManager()
        {
            BuildUi();
            ConfigureDataGridView();
            LoadDataAndBind();
            WireEvents();
            StartRealtimeClock();
            UpdateStatusBar();
        }

        // 1. Dựng toàn bộ giao diện (MenuStrip, ToolStrip, StatusStrip, Input + PictureBox, Grid) bằng code
        private void BuildUi()
        {
            Name = nameof(frmInventoryManager);
            Text = "Phần mềm Quản lý Kho và Xuất Báo cáo Tổng hợp";
            Size = new Size(1120, 700);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.LightBg;
            Font = UiTheme.FontBody;

            _errorProvider.ContainerControl = this;
            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            // --- MenuStrip ---
            menuStrip = new MenuStrip
            {
                Name = "menuStrip",
                BackColor = Color.White,
                Font = UiTheme.FontBody
            };

            var mnuSystem = new ToolStripMenuItem("&System");
            var mnuOpenFile = new ToolStripMenuItem("Open File (CSV)...", UiTheme.CreateToolIcon("open"), OnImportCsvClick)
            {
                ShortcutKeys = Keys.Control | Keys.O
            };
            var mnuSaveReport = new ToolStripMenuItem("Save Report (CSV)...", UiTheme.CreateToolIcon("save"), OnExportCsvClick)
            {
                ShortcutKeys = Keys.Control | Keys.S
            };
            var mnuExit = new ToolStripMenuItem("Exit", UiTheme.CreateToolIcon("exit"), OnExitClick)
            {
                ShortcutKeys = Keys.Alt | Keys.F4
            };
            mnuSystem.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuOpenFile,
                mnuSaveReport,
                new ToolStripSeparator(),
                mnuExit
            });

            var mnuTools = new ToolStripMenuItem("&Tools");
            var mnuImportCsv = new ToolStripMenuItem("Import CSV...", UiTheme.CreateToolIcon("import"), OnImportCsvClick)
            {
                ShortcutKeys = Keys.Control | Keys.I
            };
            var mnuExportCsv = new ToolStripMenuItem("Export CSV...", UiTheme.CreateToolIcon("export"), OnExportCsvClick)
            {
                ShortcutKeys = Keys.Control | Keys.E
            };
            mnuTools.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuImportCsv,
                mnuExportCsv
            });

            menuStrip.Items.AddRange(new ToolStripItem[] { mnuSystem, mnuTools });

            // --- ToolStrip ---
            toolStrip = new ToolStrip
            {
                Name = "toolStrip",
                GripStyle = ToolStripGripStyle.Hidden,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(6, 3, 6, 3),
                ImageScalingSize = new Size(18, 18)
            };

            toolStrip.Items.Add(new ToolStripButton("Open File", UiTheme.CreateToolIcon("open"), OnImportCsvClick)
            {
                ToolTipText = "Mở tệp dữ liệu kho CSV (Ctrl+O)"
            });
            toolStrip.Items.Add(new ToolStripButton("Save Report", UiTheme.CreateToolIcon("save"), OnExportCsvClick)
            {
                ToolTipText = "Lưu báo cáo kho hàng CSV (Ctrl+S)"
            });
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("Import CSV", UiTheme.CreateToolIcon("import"), OnImportCsvClick)
            {
                ToolTipText = "Nhập danh sách sản phẩm từ tệp CSV (Ctrl+I)"
            });
            toolStrip.Items.Add(new ToolStripButton("Export CSV", UiTheme.CreateToolIcon("export"), OnExportCsvClick)
            {
                ToolTipText = "Xuất báo cáo kho hàng ra tệp CSV (Ctrl+E)"
            });
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripButton("Exit", UiTheme.CreateToolIcon("exit"), OnExitClick)
            {
                ToolTipText = "Thoát chương trình"
            });

            // --- Header Banner ---
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = UiTheme.PrimaryBlue,
                Padding = new Padding(16, 0, 16, 0)
            };
            var lblHeader = new Label
            {
                Text = "QUẢN LÝ KHO HÀNG & XUẤT BÁO CÁO TỔNG HỢP",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = UiTheme.FontTitle,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblHeader);

            // --- StatusStrip ---
            statusStrip = new StatusStrip
            {
                Name = "statusStrip",
                BackColor = Color.White,
                SizingGrip = false
            };

            lblTotalProducts = new ToolStripStatusLabel
            {
                Name = "lblTotalProducts",
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.PrimaryBlue,
                BorderSides = ToolStripStatusLabelBorderSides.Right,
                Padding = new Padding(6, 0, 12, 0)
            };

            lblTotalValue = new ToolStripStatusLabel
            {
                Name = "lblTotalValue",
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.SuccessGreen,
                Padding = new Padding(10, 0, 10, 0)
            };

            var lblSpring = new ToolStripStatusLabel { Spring = true };

            lblClock = new ToolStripStatusLabel
            {
                Name = "lblClock",
                Font = UiTheme.FontBody,
                ForeColor = UiTheme.TextDark,
                BorderSides = ToolStripStatusLabelBorderSides.Left,
                Padding = new Padding(12, 0, 8, 0)
            };

            statusStrip.Items.AddRange(new ToolStripItem[]
            {
                lblTotalProducts,
                lblTotalValue,
                lblSpring,
                lblClock
            });

            // --- Bố cục chính ---
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 3
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // --- Khu vực trên: Thông tin sản phẩm (trái) + Ảnh sản phẩm (phải) ---
            var topPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            topPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));

            // GroupBox thông tin sản phẩm
            var grpInput = new GroupBox
            {
                Text = "Thông tin sản phẩm trong kho",
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardWhite,
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.PrimaryBlue,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 12, 0)
            };

            var inputGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 4,
                RowCount = 4
            };
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118));
            inputGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            txtProductId = new TextBox
            {
                Name = "txtProductId",
                ReadOnly = true,
                BackColor = Color.FromArgb(238, 241, 245),
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 24, 6)
            };

            txtProductName = new TextBox
            {
                Name = "txtProductName",
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 24, 6)
            };

            cboCategory = new ComboBox
            {
                Name = "cboCategory",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 24, 6)
            };
            cboCategory.Items.AddRange(_productBus.GetCategories());

            txtPrice = new TextBox
            {
                Name = "txtPrice",
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 24, 6)
            };

            numQuantity = new NumericUpDown
            {
                Name = "numQuantity",
                Minimum = 0,
                Maximum = 100000000,
                Font = UiTheme.FontBody,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 6, 24, 6)
            };

            txtImagePath = new TextBox
            {
                Name = "txtImagePath",
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252),
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.SecondaryGray,
                Dock = DockStyle.Fill,
                PlaceholderText = "Chưa chọn đường dẫn hình ảnh...",
                Margin = new Padding(4, 6, 24, 6)
            };

            inputGrid.Controls.Add(CreateFieldLabel("Mã sản phẩm:"), 0, 0);
            inputGrid.Controls.Add(txtProductId, 1, 0);
            inputGrid.Controls.Add(CreateFieldLabel("Danh mục:"), 2, 0);
            inputGrid.Controls.Add(cboCategory, 3, 0);

            inputGrid.Controls.Add(CreateFieldLabel("Tên sản phẩm:"), 0, 1);
            inputGrid.Controls.Add(txtProductName, 1, 1);
            inputGrid.Controls.Add(CreateFieldLabel("Đơn giá (VNĐ):"), 2, 1);
            inputGrid.Controls.Add(txtPrice, 3, 1);

            inputGrid.Controls.Add(CreateFieldLabel("Số lượng tồn:"), 0, 2);
            inputGrid.Controls.Add(numQuantity, 1, 2);
            inputGrid.Controls.Add(CreateFieldLabel("Đường dẫn ảnh:"), 0, 3);
            inputGrid.Controls.Add(txtImagePath, 1, 3);
            inputGrid.SetColumnSpan(txtImagePath, 3);

            _errorProvider.SetIconPadding(txtProductName, 4);
            _errorProvider.SetIconPadding(cboCategory, 4);
            _errorProvider.SetIconPadding(txtPrice, 4);

            grpInput.Controls.Add(inputGrid);

            // GroupBox hình ảnh sản phẩm
            var grpImage = new GroupBox
            {
                Text = "Ảnh đại diện sản phẩm",
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardWhite,
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.PrimaryBlue,
                Padding = new Padding(10, 8, 10, 10),
                Margin = new Padding(0)
            };

            var imgLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            imgLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            imgLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            picProductImage = new PictureBox
            {
                Name = "picProductImage",
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            SetPictureBoxImage(UiTheme.CreatePlaceholderImage());

            var imgButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 6, 0, 0)
            };

            btnChooseImage = UiTheme.CreateButton("btnChooseImage", "Chọn ảnh...", UiTheme.AccentBlue, 118, 30);
            btnRemoveImage = UiTheme.CreateButton("btnRemoveImage", "Bỏ ảnh", UiTheme.SecondaryGray, 82, 30);
            imgButtons.Controls.AddRange(new Control[] { btnChooseImage, btnRemoveImage });

            imgLayout.Controls.Add(picProductImage, 0, 0);
            imgLayout.Controls.Add(imgButtons, 0, 1);
            grpImage.Controls.Add(imgLayout);

            topPanel.Controls.Add(grpInput, 0, 0);
            topPanel.Controls.Add(grpImage, 1, 0);

            // --- Khu vực nút CRUD ---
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
            btnClear = UiTheme.CreateButton("btnClear", "Làm mới / Hủy", UiTheme.SecondaryGray, 140);

            pnlButtons.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            // --- Khu vực DataGridView ---
            dgvProducts = new DataGridView
            {
                Name = "dgvProducts",
                Dock = DockStyle.Fill
            };
            UiTheme.StyleGrid(dgvProducts);

            mainLayout.Controls.Add(topPanel, 0, 0);
            mainLayout.Controls.Add(pnlButtons, 0, 1);
            mainLayout.Controls.Add(dgvProducts, 0, 2);

            // Thứ tự Add chuẩn WinForms Docking (Fill trước, các thanh rìa ngoài cùng sau)
            Controls.Add(mainLayout);
            Controls.Add(pnlHeader);
            Controls.Add(toolStrip);
            Controls.Add(menuStrip);
            Controls.Add(statusStrip);
            MainMenuStrip = menuStrip;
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

        // 2. Cấu hình cột DataGridView thủ công bằng code (chỉ hiển thị tên file ảnh để tối ưu hiệu năng)
        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "Mã SP",
                DataPropertyName = nameof(ProductDTO.ProductId),
                FillWeight = 8
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = nameof(ProductDTO.ProductName),
                FillWeight = 28
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Danh mục",
                DataPropertyName = nameof(ProductDTO.Category),
                FillWeight = 14
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = nameof(ProductDTO.Price),
                FillWeight = 15
            };
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colQty = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = nameof(ProductDTO.Quantity),
                FillWeight = 9
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colQty);

            var colTotal = new DataGridViewTextBoxColumn
            {
                Name = "colTotalValue",
                HeaderText = "Thành tiền (VNĐ)",
                DataPropertyName = nameof(ProductDTO.TotalValue),
                FillWeight = 16
            };
            colTotal.DefaultCellStyle.Format = "N0";
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colTotal);

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colImageFile",
                HeaderText = "Tệp hình ảnh",
                DataPropertyName = nameof(ProductDTO.ImageFileName),
                FillWeight = 18
            });
        }

        // 3. Ràng buộc danh sách qua BindingSource & BindingList<ProductDTO>
        private void LoadDataAndBind()
        {
            var products = _productBus.GetAllProducts();
            products.ListChanged += Products_ListChanged;

            _bindingSource.DataSource = products;
            dgvProducts.DataSource = _bindingSource;

            txtProductId.DataBindings.Add("Text", _bindingSource, nameof(ProductDTO.ProductId), true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, nameof(ProductDTO.ProductName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(ProductDTO.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(ProductDTO.Price), true, DataSourceUpdateMode.Never, "0", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(ProductDTO.Quantity), true, DataSourceUpdateMode.Never);
            txtImagePath.DataBindings.Add("Text", _bindingSource, nameof(ProductDTO.ImagePath), true, DataSourceUpdateMode.Never);

            SyncSelectedProductImage();
        }

        private void WireEvents()
        {
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            btnChooseImage.Click += BtnChooseImage_Click;
            btnRemoveImage.Click += BtnRemoveImage_Click;

            _bindingSource.CurrentChanged += (s, e) => SyncSelectedProductImage();

            dgvProducts.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    _errorProvider.Clear();
                    _bindingSource.ResetCurrentItem();
                    SyncSelectedProductImage();
                }
            };

            FormClosing += FrmInventoryManager_FormClosing;
        }

        private void StartRealtimeClock()
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            _clockTimer.Interval = 1000;
            _clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            _clockTimer.Start();
        }

        // Cập nhật StatusStrip mỗi khi danh sách thay đổi (Thêm / Sửa / Xóa / Import)
        private void Products_ListChanged(object? sender, ListChangedEventArgs e)
        {
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            int productTypes = _productBus.GetTotalProductCount();
            int totalQty = _productBus.GetTotalStockQuantity();
            decimal totalValue = _productBus.GetTotalInventoryValue();

            lblTotalProducts.Text = $"Số mặt hàng: {productTypes} | Tổng SL tồn: {totalQty:N0}";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalValue:N0} VNĐ";
        }

        // 4. Xử lý Hình ảnh (OpenFileDialog chỉ lọc *.jpg, *.png, *.bmp)
        private void BtnChooseImage_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn hình ảnh sản phẩm",
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtImagePath.Text = ofd.FileName;
                LoadImagePreview(ofd.FileName);
            }
        }

        private void BtnRemoveImage_Click(object? sender, EventArgs e)
        {
            txtImagePath.Clear();
            SetPictureBoxImage(UiTheme.CreatePlaceholderImage());
        }

        private void SyncSelectedProductImage()
        {
            if (_bindingSource.Current is ProductDTO current)
            {
                LoadImagePreview(current.ImagePath);
            }
            else
            {
                SetPictureBoxImage(UiTheme.CreatePlaceholderImage());
            }
        }

        private void LoadImagePreview(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                SetPictureBoxImage(UiTheme.CreatePlaceholderImage("Chưa có ảnh"));
                return;
            }

            if (!File.Exists(path))
            {
                SetPictureBoxImage(UiTheme.CreatePlaceholderImage("Không tìm thấy file ảnh"));
                return;
            }

            try
            {
                // Đọc qua bản sao Bitmap để không khóa tệp ảnh gốc trên ổ cứng
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                SetPictureBoxImage(new Bitmap(img));
            }
            catch
            {
                SetPictureBoxImage(UiTheme.CreatePlaceholderImage("Ảnh không hợp lệ"));
            }
        }

        private void SetPictureBoxImage(Image newImage)
        {
            var oldImage = picProductImage.Image;
            picProductImage.Image = newImage;
            oldImage?.Dispose();
        }

        // 5. Xuất / Nhập CSV (SaveFileDialog & OpenFileDialog)
        private void OnExportCsvClick(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất báo cáo tổng hợp kho hàng (CSV)",
                Filter = "CSV Files (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = $"BaoCaoKhoHang_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _productBus.ExportCsv(sfd.FileName);
                MessageBox.Show(
                    $"Đã xuất báo cáo thành công tại:\n{sfd.FileName}",
                    "Xuất báo cáo CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể xuất tệp CSV:\n{ex.Message}",
                    "Lỗi xuất CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OnImportCsvClick(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn tệp CSV để nhập dữ liệu kho",
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                int count = _productBus.ImportCsv(ofd.FileName);
                EnsureCategoriesExist();
                _bindingSource.ResetBindings(false);
                SyncSelectedProductImage();
                UpdateStatusBar();

                MessageBox.Show(
                    $"Đã nhập thành công {count} sản phẩm từ tệp CSV.",
                    "Nhập dữ liệu CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể đọc tệp CSV:\n{ex.Message}",
                    "Lỗi nhập CSV",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void EnsureCategoriesExist()
        {
            foreach (var p in _productBus.GetAllProducts())
            {
                if (!string.IsNullOrWhiteSpace(p.Category) && !cboCategory.Items.Contains(p.Category))
                {
                    cboCategory.Items.Add(p.Category);
                }
            }
        }

        // 6. Validation bằng ErrorProvider & Thao tác CRUD
        private bool ValidateInput(out decimal validPrice)
        {
            _errorProvider.Clear();
            bool isValid = true;
            validPrice = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                _errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem == null)
            {
                _errorProvider.SetError(cboCategory, "Vui lòng chọn danh mục sản phẩm.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out validPrice) || validPrice < 0)
            {
                _errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            try
            {
                var added = _productBus.AddProduct(
                    txtProductName.Text,
                    cboCategory.SelectedItem!.ToString()!,
                    price,
                    (int)numQuantity.Value,
                    txtImagePath.Text);

                _bindingSource.Position = _bindingSource.IndexOf(added);
                SyncSelectedProductImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not ProductDTO currentProduct)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price)) return;

            try
            {
                _productBus.UpdateProduct(
                    currentProduct,
                    txtProductName.Text,
                    cboCategory.SelectedItem!.ToString()!,
                    price,
                    (int)numQuantity.Value,
                    txtImagePath.Text);

                _bindingSource.ResetCurrentItem();
                UpdateStatusBar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not ProductDTO currentProduct)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm \"{currentProduct.ProductName}\" khỏi kho?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            _productBus.DeleteProduct(currentProduct);

            if (_bindingSource.Count == 0)
            {
                ClearInputs();
            }
            else
            {
                SyncSelectedProductImage();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            _errorProvider.Clear();
            txtProductId.Clear();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtImagePath.Clear();
            SetPictureBoxImage(UiTheme.CreatePlaceholderImage());
            txtProductName.Focus();
        }

        // 7. Xác nhận thoát bằng MessageBox Yes/No
        private void OnExitClick(object? sender, EventArgs e)
        {
            Close();
        }

        private void FrmInventoryManager_FormClosing(object? sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát khỏi chương trình Quản lý Kho?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
                return;
            }

            _clockTimer.Stop();
            _clockTimer.Dispose();
            picProductImage.Image?.Dispose();
        }
    }
}
