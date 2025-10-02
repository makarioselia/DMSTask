using DTO;
using Model;

namespace Service.Interface
{
    public interface IDeviceService
    {
        Task<DeviceIncludeProperty?> GetDeviceWithPropertiesAsync(int id);
        Task<IEnumerable<Device>> GetAllDevicesAsync();
        Task<Device> AddDeviceAsync(Device device);
        Task<Device?> UpdateDeviceAsync(Device device);
        Task<bool> DeleteDeviceAsync(int id);
        Task<Device?> GetDeviceByIdAsync(int id);
    }
}
