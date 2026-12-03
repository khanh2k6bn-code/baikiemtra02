# BÀI 3: HỆ THỐNG MDI QUẢN LÝ SIÊU THỊ & ĐỒNG BỘ DỮ LIỆU BẤT ĐỒNG BỘ (C# WINFORMS)

Dự án Windows Forms (.NET 8.0) xây dựng theo kiến trúc phân lớp chuẩn **DTO – DAL – BLL – GUI** trong một Project duy nhất (`QLSieuThi`), đáp ứng trọn vẹn toàn bộ yêu cầu của **Bài 3**.

## Cấu trúc thư mục dự án

```text
QLSieuThi/
├── QLSieuThi.sln
├── QLSieuThi/
│   ├── QLSieuThi.csproj
│   ├── App.config
│   ├── Program.cs
│   ├── BLL/
│   │   ├── BaoCaoBLL.cs
│   │   └── SanPhamBLL.cs
│   ├── DAL/
│   │   ├── BaoCaoDAL.cs
│   │   └── SanPhamDAL.cs
│   ├── Data/
│   │   └── sample_products.csv
│   ├── DTO/
│   │   ├── BaoCaoDoanhThuDTO.cs
│   │   ├── DonHangRealtimeDTO.cs
│   │   └── SanPhamDTO.cs
│   └── GUI/
│       ├── UiTheme.cs
│       ├── frmMain.cs
│       ├── frmProductCatalog.cs
│       └── frmAsyncReport.cs
├── .gitattributes
├── .gitignore
└── README.md
```

## Cách mở và chạy trên Visual Studio

1. Giải nén tệp `QLSieuThi_Bai3_WinForms_MDI.zip`.
2. Nhấp đúp mở tệp **`QLSieuThi.sln`** bằng Visual Studio 2022 / 2026 (có workload *.NET desktop development*).
3. Nhấn **F5** để chạy ngay ứng dụng.

## Các kịch bản kỹ thuật đã triển khai

* **Scenario A – Kiến trúc điều hướng MDI (`frmMain`):** `IsMdiContainer = true`, `MenuStrip` (Hệ thống, Danh mục, Báo cáo, Cửa sổ: Cascade / Tile Horizontal / Tile Vertical), `StatusStrip` dùng chung có `ProgressBar`. Mở Form con kiểm tra tồn tại: đã mở thì `Activate()`, chưa mở thì tạo mới và gán `MdiParent = this`.
* **Scenario B – Bất đồng bộ `async/await` (`frmAsyncReport`):** Nút **Tải Báo Cáo Doanh Thu (4 giây)** dùng `async/await` + `Task.Run`, cập nhật `ProgressBar` trên Form Cha theo tiến độ (%) mà không làm đơ UI Thread.
* **Scenario C – Safe Cross-Thread (`frmAsyncReport`):** Tiến trình chạy ngầm mỗi 2 giây quét đơn hàng mới & tỷ giá USD, sử dụng `InvokeRequired` + `this.Invoke()` để cập nhật `Label`, `DataGridView` và `StatusStrip` an toàn tuyệt đối.
