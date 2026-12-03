using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using QLSieuThi.DTO;

namespace QLSieuThi.DAL
{
    public class BaoCaoDAL
    {
        private readonly Random _random = new Random();
        private int _orderSeq = 1000;

        /// <summary>
        /// Scenario B: Giả lập truy xuất dữ liệu lớn / tính toán nặng tốn 4 giây trên Thread phụ.
        /// </summary>
        public async Task<List<BaoCaoDoanhThuDTO>> LayBaoCaoDoanhThuNangAsync(
            IProgress<int>? progress,
            CancellationToken cancellationToken)
        {
            return await Task.Run(async () =>
            {
                // Giả lập 40 bước x 100ms = 4 giây xử lý nặng
                for (int step = 1; step <= 40; step++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    // Giả lập tính toán CPU nhẹ + I/O delay
                    double checksum = 0;
                    for (int k = 0; k < 25000; k++)
                        checksum += Math.Sqrt(k + step);

                    await Task.Delay(100, cancellationToken);
                    progress?.Report(step * 100 / 40);
                }

                var now = DateTime.Now;
                return new List<BaoCaoDoanhThuDTO>
                {
                    new BaoCaoDoanhThuDTO { MaBaoCao = "BC-01", NhomHang = "Thực phẩm",   SoDonHang = _random.Next(120, 320), SanPhamDaBan = _random.Next(400, 900), TongDoanhThu = _random.Next(25, 65) * 1_000_000m, ThoiDiemTongHop = now },
                    new BaoCaoDoanhThuDTO { MaBaoCao = "BC-02", NhomHang = "Lương thực",  SoDonHang = _random.Next(90, 210),  SanPhamDaBan = _random.Next(200, 550), TongDoanhThu = _random.Next(30, 75) * 1_000_000m, ThoiDiemTongHop = now },
                    new BaoCaoDoanhThuDTO { MaBaoCao = "BC-03", NhomHang = "Hóa mỹ phẩm", SoDonHang = _random.Next(70, 180),  SanPhamDaBan = _random.Next(150, 420), TongDoanhThu = _random.Next(18, 48) * 1_000_000m, ThoiDiemTongHop = now },
                    new BaoCaoDoanhThuDTO { MaBaoCao = "BC-04", NhomHang = "Gia vị",      SoDonHang = _random.Next(110, 260), SanPhamDaBan = _random.Next(300, 700), TongDoanhThu = _random.Next(12, 32) * 1_000_000m, ThoiDiemTongHop = now },
                    new BaoCaoDoanhThuDTO { MaBaoCao = "BC-05", NhomHang = "Đồ uống",     SoDonHang = _random.Next(150, 400), SanPhamDaBan = _random.Next(500, 1200), TongDoanhThu = _random.Next(20, 55) * 1_000_000m, ThoiDiemTongHop = now }
                };
            }, cancellationToken);
        }

        /// <summary>
        /// Scenario C: Giả lập quét đơn hàng mới & cập nhật tỷ giá định kỳ từ máy chủ.
        /// </summary>
        public DonHangRealtimeDTO QuetDuLieuRealtime()
        {
            int seq = Interlocked.Increment(ref _orderSeq);
            int soDonMoi = _random.Next(1, 18);
            decimal tyGia = 25250 + _random.Next(-80, 180);

            return new DonHangRealtimeDTO
            {
                ThoiGian = DateTime.Now.ToString("HH:mm:ss"),
                MaDon = $"SYNC-{seq}",
                SoLuongDonMoi = soDonMoi,
                TyGiaUSD = tyGia,
                TrangThai = soDonMoi >= 10 ? "Cao điểm" : "Bình thường"
            };
        }
    }
}
