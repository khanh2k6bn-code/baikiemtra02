# ỨNG DỤNG QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ (C# WINFORMS – KIẾN TRÚC 3 TẦNG)

Ứng dụng desktop xây dựng trên nền tảng **C# Windows Forms (.NET 8.0)** theo mô hình phân tầng chuẩn **DTO – DAL – BUS – GUI**, thiết kế giao diện 100% bằng code C# và áp dụng kỹ thuật **Data Binding 2 chiều** thông qua `BindingSource` và `BindingList<T>`.

---

### 1. Mục tiêu kỹ thuật & Chức năng chính
* **Cấu hình `DataGridView` bằng code (`AutoGenerateColumns = false`):** Tự định nghĩa các cột hiển thị, đặt `FullRowSelect`, khóa sửa trực tiếp (`ReadOnly = true`), phân bổ tỷ lệ cột theo `FillWeight` và định dạng tiền tệ (`N0`).
* **Data Binding 2 chiều (`BindingSource` & `BindingList<T>`):**
  * Click chọn một dòng trên lưới tự động đổ ngược toàn bộ dữ liệu lên các Control nhập liệu.
  * Thao tác **Thêm mới**, **Cập nhật**, **Xóa** phản hồi tức thì lên `DataGridView` nhờ triển khai `INotifyPropertyChanged` trên lớp `DeviceDTO`.
* **Kiểm soát dữ liệu đầu vào (`ErrorProvider`):** Hiển thị biểu tượng cảnh báo trực tiếp bên cạnh ô nhập liệu khi tên thiết bị trống, chưa chọn loại thiết bị hoặc đơn giá không hợp lệ / nhỏ hơn `0`.

---

### 2. Cấu trúc thư mục dự án (Kiến trúc 3 tầng chuẩn DTO – DAL – BUS – GUI)

```text
QLThietBiDienTu/
├── DTO/                                # Tầng đối tượng truyền dữ liệu (Data Transfer Object - C#)
│   ├── DTO.csproj
│   └── DeviceDTO.cs                    # Lớp đối tượng thiết bị (triển khai INotifyPropertyChanged)
├── DAL/                                # Tầng truy cập dữ liệu (Data Access Layer - C#)
│   ├── DAL.csproj
│   └── DeviceDAL.cs                    # Quản lý danh sách BindingList<DeviceDTO> & dữ liệu mẫu trên RAM
├── BUS/                                # Tầng xử lý nghiệp vụ (Business Logic Layer - C#)
│   ├── BUS.csproj
│   └── DeviceBUS.cs                    # Kiểm tra quy tắc nghiệp vụ & trung gian giữa GUI và DAL
├── GUI/                                # Tầng giao diện Windows Forms (.NET 8.0 - C#)
│   ├── GUI.csproj
│   ├── Program.cs                      # Điểm khởi chạy ứng dụng
│   ├── UiTheme.cs                      # Bảng màu, font chữ & tiện ích tạo Control bằng code
│   └── frmDeviceManager.cs             # Toàn bộ giao diện & xử lý Data Binding 2 chiều bằng code
├── Images/                             # Ảnh giao diện chạy thực tế dùng cho README
│   └── 01-frmDeviceManager.png
├── .gitattributes                      # Cấu hình GitHub nhận diện 100% ngôn ngữ C#
├── .gitignore
├── QLThietBiDienTu.sln                 # Tệp Solution mở bằng Visual Studio
└── README.md
```

---

### 3. Sơ đồ phụ thuộc giữa các tầng
* **`DTO`**: Tầng độc lập chứa thực thể `DeviceDTO`.
* **`DAL`**: Tham chiếu đến `DTO`.
* **`BUS`**: Tham chiếu đến `DTO` và `DAL`.
* **`GUI`**: Tham chiếu đến `DTO` và `BUS` (tuyệt đối không gọi trực tiếp xuống `DAL`).

---

### 4. Hướng dẫn cài đặt và chạy dự án
1. **Giải nén / Clone mã nguồn:** Giải nén tệp `.zip` và mở tệp **`QLThietBiDienTu.sln`** bằng **Visual Studio 2022 / 2026** (hoặc phiên bản Visual Studio mới nhất).
2. **Thiết lập Project khởi chạy:** Đảm bảo project **`GUI`** đang được đặt làm **Startup Project** (in đậm trong Solution Explorer).
3. **Chạy ứng dụng:** Nhấn **`F5`** (hoặc chạy lệnh `dotnet run --project GUI` tại thư mục gốc Solution). Ứng dụng khởi tạo sẵn dữ liệu mẫu trên bộ nhớ và chạy ngay mà không cần cài đặt cơ sở dữ liệu ngoài.

---

### 5. Giao diện chạy thực tế

#### 5.1. Giao diện Form Quản lý danh mục thiết bị điện tử (`frmDeviceManager`)
Thiết kế hoàn toàn bằng code C# gồm 3 khu vực: nhóm nhập liệu (`txtDeviceId`, `txtDeviceName`, `cboCategory`, `txtPrice`, `numQuantity`), cụm 4 nút chức năng (`btnAdd`, `btnUpdate`, `btnDelete`, `btnClear`) và bảng dữ liệu `dgvDevices` hỗ trợ Data Binding 2 chiều.

![Giao diện Form Quản lý danh mục thiết bị điện tử](Images/01-frmDeviceManager.png)

---

### 6. Kịch bản kiểm thử (Test Cases)

| STT | Chức năng | Thao tác thực hiện | Kết quả mong đợi |
| :-: | :--- | :--- | :--- |
| 1 | Khởi tạo dữ liệu | Mở ứng dụng (`F5`) | `dgvDevices` hiển thị 4 thiết bị mẫu, cột Đơn giá định dạng `N0` (`32,500,000`). |
| 2 | Binding Grid → Control | Click chọn một dòng bất kỳ trên `dgvDevices` | Thông tin Mã, Tên, Loại, Đơn giá, Tồn kho tự động đổ lên 5 ô nhập liệu. |
| 3 | Validation (Tên trống) | Bấm **Làm mới / Hủy**, để trống `txtDeviceName`, bấm **Thêm mới** | `ErrorProvider` hiện icon cảnh báo đỏ cạnh `txtDeviceName`. |
| 4 | Validation (Loại & Giá) | Chưa chọn `cboCategory` hoặc nhập `txtPrice = -100` / `"abc"` | `ErrorProvider` hiện icon cảnh báo đỏ cạnh từng ô nhập sai. |
| 5 | Thêm mới thiết bị | Nhập đầy đủ thông tin hợp lệ và bấm **Thêm mới** | Thiết bị mới tự sinh mã tăng dần và xuất hiện ngay trên `dgvDevices`. |
| 6 | Cập nhật thiết bị | Chọn 1 dòng, sửa Tên/Giá/Số lượng và bấm **Cập nhật** | Dòng tương ứng trên `dgvDevices` tự động cập nhật ngay lập tức. |
| 7 | Xóa thiết bị | Chọn 1 dòng, bấm **Xóa** → chọn **Yes** trên `MessageBox` | Thiết bị bị xóa khỏi danh sách và biến mất khỏi `dgvDevices`. |

---

### 7. Hướng dẫn đẩy mã nguồn lên GitHub
Mở **PowerShell / Git Bash** ngay tại thư mục gốc chứa tệp `QLThietBiDienTu.sln` và thực hiện:

```bash
git init
git add .
git commit -m "Hoan thien Bai 1: Quan ly danh muc thiet bi dien tu (C# WinForms 3 tang)"
git branch -M main
git remote add origin https://github.com/<ten-tai-khoan>/<ten-repo>.git
git push -u origin main
```
