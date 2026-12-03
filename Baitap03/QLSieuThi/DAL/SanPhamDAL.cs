using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using QLSieuThi.DTO;

namespace QLSieuThi.DAL
{
    public class SanPhamDAL
    {
        private static readonly BindingList<SanPhamDTO> _danhSach = new BindingList<SanPhamDTO>
        {
            new SanPhamDTO { MaSP = "SP001", TenSP = "Sữa tươi Vinamilk 1L", LoaiSP = "Thực phẩm", DonGia = 34000, SoLuongTon = 120, DuongDanAnh = "" },
            new SanPhamDTO { MaSP = "SP002", TenSP = "Gạo ST25 Túi 5kg", LoaiSP = "Lương thực", DonGia = 185000, SoLuongTon = 45, DuongDanAnh = "" },
            new SanPhamDTO { MaSP = "SP003", TenSP = "Nước giặt OMO 3.6kg", LoaiSP = "Hóa mỹ phẩm", DonGia = 215000, SoLuongTon = 60, DuongDanAnh = "" },
            new SanPhamDTO { MaSP = "SP004", TenSP = "Dầu ăn Neptune 2L", LoaiSP = "Gia vị", DonGia = 128000, SoLuongTon = 80, DuongDanAnh = "" },
            new SanPhamDTO { MaSP = "SP005", TenSP = "Nước suối Lavie 500ml (Thùng 24)", LoaiSP = "Đồ uống", DonGia = 96000, SoLuongTon = 150, DuongDanAnh = "" }
        };

        public BindingList<SanPhamDTO> GetAll() => _danhSach;

        public void Add(SanPhamDTO sp) => _danhSach.Add(sp);

        public void Delete(SanPhamDTO sp) => _danhSach.Remove(sp);

        public void ExportCsv(string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaSP,TenSP,LoaiSP,DonGia,SoLuongTon,DuongDanAnh");

            foreach (var sp in _danhSach)
            {
                sb.AppendLine(string.Join(",",
                    EscapeCsv(sp.MaSP),
                    EscapeCsv(sp.TenSP),
                    EscapeCsv(sp.LoaiSP),
                    sp.DonGia.ToString(CultureInfo.InvariantCulture),
                    sp.SoLuongTon.ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(sp.DuongDanAnh)));
            }

            // UTF-8 BOM để mở trực tiếp trên Excel không lỗi font tiếng Việt
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        public int ImportCsv(string filePath)
        {
            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0) return 0;

            var imported = new List<SanPhamDTO>();
            char delimiter = lines[0].Contains(';') && !lines[0].Contains(',') ? ';' : ',';

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var cols = ParseCsvLine(line, delimiter);
                if (cols.Count < 5) continue;

                // Bỏ qua dòng tiêu đề
                string first = cols[0].Trim().TrimStart('﻿').ToLowerInvariant();
                if (i == 0 && (first == "masp" || first == "id" || first == "mã sp"))
                    continue;

                if (!decimal.TryParse(cols[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                    price = 0;
                if (!int.TryParse(cols[4].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out int qty))
                    qty = 0;

                imported.Add(new SanPhamDTO
                {
                    MaSP = cols[0].Trim().TrimStart('﻿'),
                    TenSP = cols[1].Trim(),
                    LoaiSP = cols[2].Trim(),
                    DonGia = price < 0 ? 0 : price,
                    SoLuongTon = qty < 0 ? 0 : qty,
                    DuongDanAnh = cols.Count > 5 ? cols[5].Trim() : ""
                });
            }

            if (imported.Count > 0)
            {
                _danhSach.RaiseListChangedEvents = false;
                _danhSach.Clear();
                foreach (var item in imported) _danhSach.Add(item);
                _danhSach.RaiseListChangedEvents = true;
                _danhSach.ResetBindings();
            }

            return imported.Count;
        }

        private static string EscapeCsv(string? value)
        {
            string s = value ?? "";
            if (s.Contains(',') || s.Contains('"') || s.Contains('
') || s.Contains(''))
                return $""{s.Replace(""", """")}"";
            return s;
        }

        private static List<string> ParseCsvLine(string line, char delimiter)
        {
            var result = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            result.Add(current.ToString());
            return result;
        }
    }
}
