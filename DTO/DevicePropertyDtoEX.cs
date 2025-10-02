using Model;

namespace DTO
{
    public static class DevicePropertyDtoEX
    {
        public static DevicePropertyDTO ToDevicePropertyDTO(this DevicePropertyValue deviceProperty)
        {
            if (deviceProperty == null) return null;
            return new DevicePropertyDTO
            {
                Id = deviceProperty.Id,
                Name = deviceProperty.Device.Name,
                Type = deviceProperty.Device.Category.CategoryName,
                IsRequired = deviceProperty.Property.IsRequired,
            };
        }

    }
}
