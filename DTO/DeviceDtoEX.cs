using Model;

namespace DTO
{
    public static class DeviceDtoEX
    {
        public static DeviceDTO ToDeviceDTO(this Device device)
        {
            if (device == null) return null;
            return new DeviceDTO
            {
                Id = device.Id,
                Name = device.Name,
                AcquisitionDate = device.AcquisitionDate,
                Memo = device.Memo,
                CategoryId = device.CategoryId,
                CategoryName = device.Category?.CategoryName ?? string.Empty
            };
        }

        public static Device ToDevice(this DeviceDTO deviceDTO)
        {
            if (deviceDTO == null) return null;
            return new Device
            {
                Id = deviceDTO.Id,
                Name = deviceDTO.Name,
                AcquisitionDate = deviceDTO.AcquisitionDate,
                Memo = deviceDTO.Memo,
                CategoryId = deviceDTO.CategoryId
            };
        }

        public static List<DeviceDTO> ToDeviceDTOList(this IEnumerable<Device> devices)
        {
            return devices?.Select(d => d.ToDeviceDTO()).ToList() ?? new List<DeviceDTO>();
        }

        public static List<Device> ToDeviceList(this IEnumerable<DeviceDTO> deviceDTOs)
        {
            return deviceDTOs?.Select(d => d.ToDevice()).ToList() ?? new List<Device>();
        }
    }
}
