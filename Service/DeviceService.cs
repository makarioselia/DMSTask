using DTO;
using Model;
using Repository;
using Service.Interface;

namespace Service
{
    public class DeviceService : IDeviceService
    {
        private readonly IDeviceRepository _deviceRepository;

        public DeviceService(IDeviceRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        public async Task<DeviceIncludeProperty?> GetDeviceWithPropertiesAsync(int id)
        {
            return await _deviceRepository.GetDeviceWithPropertiesAsync(id);
        }

        public async Task<IEnumerable<Device>> GetAllDevicesAsync()
        {
            return await _deviceRepository.GetAllDevicesAsync();
        }

        public async Task<Device> AddDeviceAsync(Device device)
        {
            return await _deviceRepository.AddDeviceAsync(device);
        }

        public async Task<Device?> UpdateDeviceAsync(Device device)
        {
            return await _deviceRepository.UpdateDeviceAsync(device);
        }

        public async Task<bool> DeleteDeviceAsync(int id)
        {
            return await _deviceRepository.DeleteDeviceAsync(id);
        }
        public async Task<Device?> GetDeviceByIdAsync(int id)
        {
            return await _deviceRepository.GetByIdAsync(id);
        }
    }
}
