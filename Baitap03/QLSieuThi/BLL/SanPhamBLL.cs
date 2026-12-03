using System;
using System.ComponentModel;
using System.Linq;
using QLSieuThi.DAL;
using QLSieuThi.DTO;

namespace QLSieuThi.BLL
{
    public class SanPhamBLL
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public BindingList<SanPhamDTO> LayDanhSach() => _dal.GetAll();

        public string TaoMaMoi()
        {
            var list = _dal.GetAll();
            int maxNum = 0;
            foreach (var sp in list)
            {
                if (sp.MaSP.StartsWith("SP", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(sp.MaSP.Substring(2), out int num) &&
                    num > maxNum)
                {
                    maxNum = num;
                }
            }
            return $"SP{maxNum + 1:D3}";
        }

        public void ThemSanPham(SanPhamDTO sp)
        {
            Validate(sp);
            _dal.Add(sp);
        }

        public void XoaSanPham(SanPhamDTO sp) => _dal.Delete(sp);

        public void Validate(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP))
                throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(sp.LoaiSP))
                throw new ArgumentException("Vui lòng chọn loại sản phẩm.");
            if (sp.DonGia < 0)
                throw new ArgumentException("Đơn giá không được nhỏ hơn 0.");
            if (sp.SoLuongTon < 0)
                throw new ArgumentException("Số lượng tồn không được nhỏ hơn 0.");
        }

        public (int TongMatHang, int TongSoLuong, decimal TongGiaTri) ThongKeKho()
        {
            var list = _dal.GetAll();
            return (list.Count, list.Sum(x => x.SoLuongTon), list.Sum(x => x.ThanhTien));
        }

        public void XuatCsv(string filePath) => _dal.ExportCsv(filePath);

        public int NhapCsv(string filePath) => _dal.ImportCsv(filePath);
    }
}
