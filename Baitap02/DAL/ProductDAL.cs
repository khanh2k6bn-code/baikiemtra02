using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using QLKhoHang.DTO;

namespace QLKhoHang.DAL
{
    public class ProductDAL
    {
        private readonly BindingList<ProductDTO> _products;
        private int _nextId = 1;

        public ProductDAL()
        {
            _products = new BindingList<ProductDTO>
            {
                new ProductDTO
                {
                    ProductId = _nextId++,
                    ProductName = "Laptop Dell XPS 13 9340",
                    Category = "Laptop",
                    Price = 34500000,
                    Quantity = 10,
                    ImagePath = string.Empty
                },
                new ProductDTO
                {
                    ProductId = _nextId++,
                    ProductName = "iPhone 16 Pro Max 256GB",
                    Category = "Điện thoại",
                    Price = 32990000,
                    Quantity = 18,
                    ImagePath = string.Empty
                },
                new ProductDTO
                {
                    ProductId = _nextId++,
                    ProductName = "Màn hình LG UltraGear 27 inch",
                    Category = "Màn hình",
                    Price = 6950000,
                    Quantity = 15,
                    ImagePath = string.Empty
                },
                new ProductDTO
                {
                    ProductId = _nextId++,
                    ProductName = "Bàn phím cơ Keychron K8 Pro",
                    Category = "Phụ kiện",
                    Price = 2490000,
                    Quantity = 35,
                    ImagePath = string.Empty
                },
                new ProductDTO
                {
                    ProductId = _nextId++,
                    ProductName = "Ổ cứng SSD Samsung 990 Pro 1TB",
                    Category = "Linh kiện",
                    Price = 2850000,
                    Quantity = 24,
                    ImagePath = string.Empty
                }
            };
        }

        public BindingList<ProductDTO> GetAll() => _products;

        public string[] GetCategories() => new[]
        {
            "Laptop",
            "Điện thoại",
            "Máy tính bảng",
            "Màn hình",
            "Linh kiện",
            "Phụ kiện"
        };

        public ProductDTO Insert(ProductDTO product)
        {
            product.ProductId = _nextId++;
            _products.Add(product);
            return product;
        }

        public void Update(ProductDTO target, string name, string category, decimal price, int quantity, string imagePath)
        {
            target.ProductName = name;
            target.Category = category;
            target.Price = price;
            target.Quantity = quantity;
            target.ImagePath = imagePath;
        }

        public bool Delete(ProductDTO product)
        {
            return _products.Remove(product);
        }

        /// <summary>
        /// Xuất toàn bộ danh sách sản phẩm ra tệp CSV chuẩn UTF-8 BOM (mở trực tiếp bằng Excel không lỗi font).
        /// </summary>
        public void ExportToCsv(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ProductId,ProductName,Category,Price,Quantity,TotalValue,ImagePath");

            foreach (var p in _products)
            {
                string line = string.Join(",",
                    p.ProductId.ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(p.ProductName),
                    EscapeCsv(p.Category),
                    p.Price.ToString("0.##", CultureInfo.InvariantCulture),
                    p.Quantity.ToString(CultureInfo.InvariantCulture),
                    p.TotalValue.ToString("0.##", CultureInfo.InvariantCulture),
                    EscapeCsv(p.ImagePath));
                sb.AppendLine(line);
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        /// <summary>
        /// Đọc dữ liệu từ tệp CSV (phân cách bằng dấu phẩy hoặc dấu chấm phẩy) và nạp lại vào BindingList.
        /// </summary>
        public int ImportFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy tệp CSV đã chọn.", filePath);

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0)
                throw new InvalidDataException("Tệp CSV rỗng, không có dữ liệu để nhập.");

            char delimiter = DetectDelimiter(lines[0]);
            var imported = new List<ProductDTO>();
            int autoId = 1;

            for (int i = 0; i < lines.Length; i++)
            {
                string rawLine = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(rawLine)) continue;

                List<string> cols = ParseCsvLine(rawLine, delimiter);

                if (i == 0 && IsHeaderRow(cols))
                    continue;

                if (cols.Count < 5)
                    continue;

                int id = int.TryParse(cols[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedId) && parsedId > 0
                    ? parsedId
                    : autoId;

                string name = cols[1].Trim();
                string category = cols[2].Trim();

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                if (!TryParseDecimal(cols[3], out decimal price) || price < 0)
                    price = 0;

                if (!int.TryParse(cols[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity) || quantity < 0)
                    quantity = 0;

                // Hỗ trợ cả định dạng 6 cột (không có TotalValue) lẫn 7 cột (có TotalValue)
                string imagePath = string.Empty;
                if (cols.Count >= 7)
                    imagePath = cols[6].Trim();
                else if (cols.Count == 6)
                    imagePath = cols[5].Trim();

                imported.Add(new ProductDTO
                {
                    ProductId = id,
                    ProductName = name,
                    Category = string.IsNullOrWhiteSpace(category) ? "Phụ kiện" : category,
                    Price = price,
                    Quantity = quantity,
                    ImagePath = imagePath
                });

                autoId = Math.Max(autoId, id + 1);
            }

            if (imported.Count == 0)
                throw new InvalidDataException("Không tìm thấy dòng sản phẩm hợp lệ nào trong tệp CSV.");

            _products.RaiseListChangedEvents = false;
            try
            {
                _products.Clear();
                foreach (var item in imported)
                {
                    _products.Add(item);
                }
            }
            finally
            {
                _products.RaiseListChangedEvents = true;
                _products.ResetBindings();
            }

            _nextId = _products.Max(p => p.ProductId) + 1;
            return imported.Count;
        }

        private static bool IsHeaderRow(List<string> cols)
        {
            if (cols.Count < 2) return false;
            string first = cols[0].Trim().TrimStart('\uFEFF').ToLowerInvariant();
            return first == "productid" || first == "id" || first == "masp" || first == "mã sp";
        }

        private static char DetectDelimiter(string headerLine)
        {
            int commas = headerLine.Count(c => c == ',');
            int semicolons = headerLine.Count(c => c == ';');
            return semicolons > commas ? ';' : ',';
        }

        private static bool TryParseDecimal(string raw, out decimal result)
        {
            string cleaned = raw.Trim();
            if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
                return true;
            if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out result))
                return true;
            return false;
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            bool mustQuote = value.Contains(',') || value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
            string escaped = value.Replace("\"", "\"\"");
            return mustQuote ? $"\"{escaped}\"" : escaped;
        }

        private static List<string> ParseCsvLine(string line, char delimiter)
        {
            var fields = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == delimiter)
                    {
                        fields.Add(current.ToString());
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            fields.Add(current.ToString());
            return fields;
        }
    }
}
