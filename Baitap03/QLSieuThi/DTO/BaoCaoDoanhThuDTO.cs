using System;

namespace QLSieuThi.DTO
{
    public class BaoCaoDoanhThuDTO
    {
        public string MaBaoCao { get; set; } = "";
        public string NhomHang { get; set; } = "";
        public int SoDonHang { get; set; }
        public int SanPhamDaBan { get; set; }
        public decimal TongDoanhThu { get; set; }
        public DateTime ThoiDiemTongHop { get; set; }
    }
}
