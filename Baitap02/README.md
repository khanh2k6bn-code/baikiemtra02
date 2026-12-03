# PHẦN MỀM QUẢN LÝ KHO VÀ XUẤT BÁO CÁO TỔNG HỢP (C# WINFORMS – KIẾN TRÚC 3 TẦNG)

Ứng dụng desktop hoàn chỉnh cho **Bài 2** xây dựng trên nền tảng **C# Windows Forms (.NET 8.0)** theo mô hình phân tầng chuẩn **DTO – DAL – BUS – GUI**, thiết kế giao diện 100% bằng code C# kết hợp **System Dialogs (`OpenFileDialog`, `SaveFileDialog`, `MessageBox`)**, quản lý đường dẫn hình ảnh và thanh điều khiển chuẩn (`MenuStrip`, `ToolStrip`, `StatusStrip`).

---

### 1. Chức năng & Yêu cầu kỹ thuật đã hoàn thiện
* **Thanh điều khiển tiêu chuẩn:**
  * `MenuStrip`: `System` (`Open File`, `Save Report`, `Exit`) và `Tools` (`Import CSV`, `Export CSV`) kèm phím tắt.
  * `ToolStrip`: Các nút công cụ nhanh có biểu tượng Icon tạo hoàn toàn bằng code.
  * `StatusStrip`: Hiển thị tổng số mặt hàng, tổng số lượng tồn kho, tổng giá trị kho (VNĐ) tự động cập nhật ngay khi danh sách thay đổi và đồng hồ thời gian thực.
* **Quản lý hình ảnh sản phẩm (`OpenFileDialog` & `PictureBox`):**
  * Nút **Chọn ảnh...** lọc định dạng `*.jpg, *.jpeg, *.png, *.bmp`, hiển thị ngay lên `picProductImage` (không khóa file gốc trên ổ cứng) và lưu đường dẫn vào `ProductDTO.ImagePath`.
  * `DataGridView` chỉ hiển thị tên tệp ảnh (`ImageFileName`) thay vì nạp trực tiếp ảnh vào từng dòng để tối ưu hiệu năng.
* **Nhập / Xuất báo cáo CSV (`OpenFileDialog` & `SaveFileDialog`):**
  * **Export CSV:** Xuất chuẩn UTF-8 BOM mở trực tiếp bằng Excel không lỗi font tiếng Việt.
  * **Import CSV:** Hỗ trợ dấu phẩy (`,`) và chấm phẩy (`;`), tự parse thành `ProductDTO` và nạp lại vào `BindingList<ProductDTO>`.
* **Data Binding 2 chiều & Validation:** Kế thừa đầy đủ cơ chế `BindingSource`, `BindingList<T>`, `INotifyPropertyChanged`, `ErrorProvider` và xác nhận thoát bằng `MessageBox` Yes/No.

---

### 2. Cấu trúc thư mục dự án (DTO – DAL – BUS – GUI)

```text
QLKhoHang/
├── DTO/                                # Tầng đối tượng truyền dữ liệu (C#)
│   ├── DTO.csproj
│   └── ProductDTO.cs                   # Thực thể sản phẩm kho (INotifyPropertyChanged)
├── DAL/                                # Tầng truy cập dữ liệu & đọc/ghi CSV (C#)
│   ├── DAL.csproj
│   └── ProductDAL.cs                   # Quản lý BindingList<ProductDTO>, Import/Export CSV
├── BUS/                                # Tầng nghiệp vụ & tính tổng kho (C#)
│   ├── BUS.csproj
│   └── ProductBUS.cs                   # Validation, nghiệp vụ CRUD & thống kê tổng kho
├── GUI/                                # Tầng giao diện Windows Forms (.NET 8.0)
│   ├── GUI.csproj
│   ├── Program.cs                      # Điểm khởi chạy ứng dụng
│   ├── UiTheme.cs                      # Giao diện, bảng màu, icon ToolStrip & placeholder ảnh
│   └── frmInventoryManager.cs          # Form chính quản lý kho, hình ảnh & System Dialogs
├── Data/
│   └── sample_inventory.csv            # Tệp CSV mẫu để test chức năng Import CSV ngay
├── .gitattributes
├── .gitignore
├── QLKhoHang.sln                       # Tệp Solution mở trực tiếp bằng Visual Studio
└── README.md
```

---

### 3. Hướng dẫn mở và chạy ngay trong Visual Studio
1. Giải nén tệp `.zip` ra một thư mục riêng.
2. Mở tệp **`QLKhoHang.sln`** bằng **Visual Studio 2022 / 2026** (cài sẵn workload *.NET Desktop Development*).
3. Đảm bảo project **`GUI`** đang được đặt làm **Startup Project** (in đậm trong Solution Explorer; nếu chưa, chuột phải `GUI` → **Set as Startup Project**).
4. Nhấn **`F5`** để chạy ngay — toàn bộ Project Reference (`DAL → DTO`, `BUS → DAL + DTO`, `GUI → BUS + DTO`) và `namespace` đã được cấu hình sẵn.
