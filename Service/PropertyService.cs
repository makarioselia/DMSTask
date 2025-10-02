using Model;
using Repository.InterFace;
using Service.Interface;

namespace Service
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;

        public PropertyService(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<DeviceProperty> AddPropertyAsync(DeviceProperty property)
        {
            return await _propertyRepository.AddPropertyAsync(property);
        }

        public async Task<bool> DeletePropertyAsync(int id)
        {
            return await _propertyRepository.DeletePropertyAsync(id);
        }

        public async Task<List<DeviceProperty>> GetAllPropertiesAsync()
        {
            return await _propertyRepository.GetAllPropertiesAsync();
        }

        public async Task<DeviceProperty?> GetPropertyAsync(int id)
        {
            return await _propertyRepository.GetPropertyAsync(id);
        }

        public async Task<DeviceProperty?> UpdatePropertyAsync(DeviceProperty property)
        {
            return await _propertyRepository.UpdatePropertyAsync(property);
        }

        public async Task<List<DeviceProperty>> GetPropertiesByCategoryIdAsync(int categoryId)
        {
            return await _propertyRepository.GetPropertiesByCategoryIdAsync(categoryId);
        }
    }
}
