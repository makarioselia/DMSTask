using Model;
using Repository.InterFace;
using Service.Interface;

namespace Service
{
    public class DevicePropertyValueService : IDevicePropertyValueService
    {
        private readonly IDevicePropertyValueRepository _dpvRepository;

        public DevicePropertyValueService(IDevicePropertyValueRepository dpvRepository)
        {
            _dpvRepository = dpvRepository;
        }

        public async Task<DevicePropertyValue> AddDevicePropertyValueAsync(DevicePropertyValue dpv)
        {
            return await _dpvRepository.AddDevicePropertyValueAsync(dpv);
        }

        public async Task<bool> DeleteDevicePropertyValueAsync(int id)
        {
            return await _dpvRepository.DeleteDevicePropertyValueAsync(id);
        }

        public async Task<IEnumerable<DevicePropertyValue>> GetAllDevicePropertyValuesAsync()
        {
            return await _dpvRepository.GetAllDevicePropertyValuesAsync();
        }

        public async Task<DevicePropertyValue?> GetDevicePropertyValueAsync(int id)
        {
            return await _dpvRepository.GetDevicePropertyValueAsync(id);
        }

        public async Task<List<DevicePropertyValue>> GetDevicePropertiesAsync(int deviceId)
        {
            return await _dpvRepository.GetDevicePropertiesAsync(deviceId);
        }

        public async Task<DevicePropertyValue?> UpdateDevicePropertyValueAsync(DevicePropertyValue dpv)
        {
            return await _dpvRepository.UpdateDevicePropertyValueAsync(dpv);
        }
    }
}
