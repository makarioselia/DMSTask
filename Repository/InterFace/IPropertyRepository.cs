using Model;

namespace Repository.InterFace
{
    public interface IPropertyRepository : IGenericRepository<DeviceProperty>
    {
        Task<List<DeviceProperty>> GetPropertiesByCategoryIdAsync(int categoryId);
        Task<DeviceProperty> AddPropertyAsync(DeviceProperty property);
        Task<DeviceProperty?> UpdatePropertyAsync(DeviceProperty property);
        Task<bool> DeletePropertyAsync(int id);
        Task<List<DeviceProperty>> GetAllPropertiesAsync();
        Task<DeviceProperty?> GetPropertyAsync(int id);
    }
}
