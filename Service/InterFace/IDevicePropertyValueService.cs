using Model;

namespace Service.Interface
{
    public interface IDevicePropertyValueService
    {
        Task<List<DevicePropertyValue>> GetDevicePropertiesAsync(int deviceId);
        Task<DevicePropertyValue> AddDevicePropertyValueAsync(DevicePropertyValue dpv);
        Task<DevicePropertyValue?> UpdateDevicePropertyValueAsync(DevicePropertyValue dpv);
        Task<bool> DeleteDevicePropertyValueAsync(int id);
        Task<DevicePropertyValue?> GetDevicePropertyValueAsync(int id);
        Task<IEnumerable<DevicePropertyValue>> GetAllDevicePropertyValuesAsync();
    }
}
