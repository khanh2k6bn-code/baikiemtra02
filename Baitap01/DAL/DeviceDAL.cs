using System.ComponentModel;
using QLThietBiDienTu.DTO;

namespace QLThietBiDienTu.DAL
{
    public class DeviceDAL
    {
        private readonly BindingList<DeviceDTO> _devices;
        private int _nextId = 1;

        public DeviceDAL()
        {
            _devices = new BindingList<DeviceDTO>
            {
                new DeviceDTO { DeviceId = _nextId++, DeviceName = "Laptop Dell XPS 13", Category = "Laptop", Price = 32500000, Quantity = 12 },
                new DeviceDTO { DeviceId = _nextId++, DeviceName = "iPhone 15 Pro Max", Category = "Điện thoại", Price = 29990000, Quantity = 20 },
                new DeviceDTO { DeviceId = _nextId++, DeviceName = "Màn hình LG UltraGear 27\"", Category = "Màn hình", Price = 6800000, Quantity = 15 },
                new DeviceDTO { DeviceId = _nextId++, DeviceName = "Tai nghe Sony WH-1000XM5", Category = "Phụ kiện", Price = 7490000, Quantity = 30 }
            };
        }

        public BindingList<DeviceDTO> GetAll() => _devices;

        public string[] GetCategories() => new[]
        {
            "Laptop",
            "Điện thoại",
            "Máy tính bảng",
            "Màn hình",
            "Phụ kiện"
        };

        public DeviceDTO Insert(DeviceDTO device)
        {
            device.DeviceId = _nextId++;
            _devices.Add(device);
            return device;
        }

        public void Update(DeviceDTO target, string name, string category, decimal price, int quantity)
        {
            target.DeviceName = name;
            target.Category = category;
            target.Price = price;
            target.Quantity = quantity;
        }

        public bool Delete(DeviceDTO device)
        {
            return _devices.Remove(device);
        }
    }
}
