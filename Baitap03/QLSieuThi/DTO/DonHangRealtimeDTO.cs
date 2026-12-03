using System;

namespace QLSieuThi.DTO
{
    public class DonHangRealtimeDTO
    {
        public string ThoiGian { get; set; } = "";
        public string MaDon { get; set; } = "";
        public int SoLuongDonMoi { get; set; }
        public decimal TyGiaUSD { get; set; }
        public string TrangThai { get; set; } = "";
    }
}
