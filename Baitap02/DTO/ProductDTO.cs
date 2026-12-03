using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace QLKhoHang.DTO
{
    public class ProductDTO : INotifyPropertyChanged
    {
        private int _productId;
        private string _productName = string.Empty;
        private string _category = string.Empty;
        private decimal _price;
        private int _quantity;
        private string _imagePath = string.Empty;

        public int ProductId
        {
            get => _productId;
            set
            {
                if (_productId == value) return;
                _productId = value;
                OnPropertyChanged();
            }
        }

        public string ProductName
        {
            get => _productName;
            set
            {
                if (_productName == value) return;
                _productName = value;
                OnPropertyChanged();
            }
        }

        public string Category
        {
            get => _category;
            set
            {
                if (_category == value) return;
                _category = value;
                OnPropertyChanged();
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (_price == value) return;
                _price = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalValue));
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity == value) return;
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalValue));
            }
        }

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                string normalized = value ?? string.Empty;
                if (_imagePath == normalized) return;
                _imagePath = normalized;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        public decimal TotalValue => Price * Quantity;

        public string ImageFileName =>
            string.IsNullOrWhiteSpace(ImagePath)
                ? "(Chưa chọn ảnh)"
                : Path.GetFileName(ImagePath);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
