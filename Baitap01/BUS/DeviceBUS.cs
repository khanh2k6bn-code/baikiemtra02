using System;
using System.ComponentModel;
using QLThietBiDienTu.DAL;
using QLThietBiDienTu.DTO;

namespace QLThietBiDienTu.BUS
{
    public class DeviceBUS
    {
        private readonly DeviceDAL _dal = new DeviceDAL();

        public BindingList<DeviceDTO> GetAllDevices() => _dal.GetAll();

        public string[] GetCategories() => _dal.GetCategories();

        public DeviceDTO AddDevice(string name, string category, decimal price, int quantity)
        {
            Validate(name, category, price, quantity);

            var device = new DeviceDTO
            {
                DeviceName = name.Trim(),
                Category = category.Trim(),
                Price = price,
                Quantity = quantity
            };

            return _dal.Insert(device);
        }

        public void UpdateDevice(DeviceDTO target, string name, string category, decimal price, int quantity)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target), "Vui lòng chọn thiết bị cần cập nhật.");

            Validate(name, category, price, quantity);
            _dal.Update(target, name.Trim(), category.Trim(), price, quantity);
        }

        public bool DeleteDevice(DeviceDTO target)
        {
            if (target == null) return false;
            return _dal.Delete(target);
        }

        private static void Validate(string name, string category, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên thiết bị không được để trống.");
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Vui lòng chọn loại thiết bị.");
            if (price < 0)
                throw new ArgumentException("Đơn giá không được nhỏ hơn 0.");
            if (quantity < 0)
                throw new ArgumentException("Số lượng tồn không được nhỏ hơn 0.");
        }
    }
}
