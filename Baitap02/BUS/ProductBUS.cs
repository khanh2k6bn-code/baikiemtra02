using System;
using System.ComponentModel;
using System.Linq;
using QLKhoHang.DAL;
using QLKhoHang.DTO;

namespace QLKhoHang.BUS
{
    public class ProductBUS
    {
        private readonly ProductDAL _dal = new ProductDAL();

        public BindingList<ProductDTO> GetAllProducts() => _dal.GetAll();

        public string[] GetCategories() => _dal.GetCategories();

        public ProductDTO AddProduct(string name, string category, decimal price, int quantity, string imagePath)
        {
            Validate(name, category, price, quantity);

            var product = new ProductDTO
            {
                ProductName = name.Trim(),
                Category = category.Trim(),
                Price = price,
                Quantity = quantity,
                ImagePath = imagePath?.Trim() ?? string.Empty
            };

            return _dal.Insert(product);
        }

        public void UpdateProduct(ProductDTO target, string name, string category, decimal price, int quantity, string imagePath)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target), "Vui lòng chọn sản phẩm cần cập nhật.");

            Validate(name, category, price, quantity);
            _dal.Update(target, name.Trim(), category.Trim(), price, quantity, imagePath?.Trim() ?? string.Empty);
        }

        public bool DeleteProduct(ProductDTO target)
        {
            if (target == null) return false;
            return _dal.Delete(target);
        }

        public void ExportCsv(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Đường dẫn tệp xuất báo cáo không hợp lệ.");

            _dal.ExportToCsv(filePath);
        }

        public int ImportCsv(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Đường dẫn tệp CSV cần nhập không hợp lệ.");

            return _dal.ImportFromCsv(filePath);
        }

        public int GetTotalProductCount() => _dal.GetAll().Count;

        public int GetTotalStockQuantity() => _dal.GetAll().Sum(p => p.Quantity);

        public decimal GetTotalInventoryValue() => _dal.GetAll().Sum(p => p.TotalValue);

        private static void Validate(string name, string category, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Vui lòng chọn danh mục sản phẩm.");
            if (price < 0)
                throw new ArgumentException("Đơn giá không được nhỏ hơn 0.");
            if (quantity < 0)
                throw new ArgumentException("Số lượng tồn không được nhỏ hơn 0.");
        }
    }
}
