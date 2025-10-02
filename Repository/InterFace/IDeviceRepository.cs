using DTO;
using Model;

namespace Repository
{
    public interface IDeviceRepository : IGenericRepository<Device>
    {
        Task<DeviceIncludeProperty?> GetDeviceWithPropertiesAsync(int id);
        Task<IEnumerable<Device>> GetAllDevicesAsync();
        Task<Device> AddDeviceAsync(Device device);
        Task<Device?> UpdateDeviceAsync(Device device);
        Task<bool> DeleteDeviceAsync(int id);

    }
}
