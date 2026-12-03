using System.ComponentModel;
using System.IO;

namespace QLSieuThi.DTO
{
    public class SanPhamDTO : INotifyPropertyChanged
    {
        private string _maSP = "";
        private string _tenSP = "";
        private string _loaiSP = "";
        private decimal _donGia;
        private int _soLuongTon;
        private string _duongDanAnh = "";

        public string MaSP
        {
            get => _maSP;
            set { _maSP = value; OnPropertyChanged(nameof(MaSP)); }
        }

        public string TenSP
        {
            get => _tenSP;
            set { _tenSP = value; OnPropertyChanged(nameof(TenSP)); }
        }

        public string LoaiSP
        {
            get => _loaiSP;
            set { _loaiSP = value; OnPropertyChanged(nameof(LoaiSP)); }
        }

        public decimal DonGia
        {
            get => _donGia;
            set
            {
                _donGia = value;
                OnPropertyChanged(nameof(DonGia));
                OnPropertyChanged(nameof(ThanhTien));
            }
        }

        public int SoLuongTon
        {
            get => _soLuongTon;
            set
            {
                _soLuongTon = value;
                OnPropertyChanged(nameof(SoLuongTon));
                OnPropertyChanged(nameof(ThanhTien));
            }
        }

        public decimal ThanhTien => DonGia * SoLuongTon;

        public string DuongDanAnh
        {
            get => _duongDanAnh;
            set
            {
                _duongDanAnh = value ?? "";
                OnPropertyChanged(nameof(DuongDanAnh));
                OnPropertyChanged(nameof(TenFileAnh));
            }
        }

        public string TenFileAnh => string.IsNullOrWhiteSpace(_duongDanAnh)
            ? "(Chưa có ảnh)"
            : Path.GetFileName(_duongDanAnh);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
