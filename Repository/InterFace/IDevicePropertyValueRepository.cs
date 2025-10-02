using Model;

namespace Repository.InterFace
{
    public interface IDevicePropertyValueRepository
    {
        Task<List<DevicePropertyValue>> GetDevicePropertiesAsync(int deviceId);
        Task<DevicePropertyValue> AddDevicePropertyValueAsync(DevicePropertyValue dpv);
        Task<DevicePropertyValue?> UpdateDevicePropertyValueAsync(DevicePropertyValue dpv);
        Task<bool> DeleteDevicePropertyValueAsync(int id);
        Task<DevicePropertyValue?> GetDevicePropertyValueAsync(int id);
        Task<IEnumerable<DevicePropertyValue>> GetAllDevicePropertyValuesAsync();
    }
}

