using Data;
using DTO;
using Microsoft.EntityFrameworkCore;
using Model;

namespace Repository
{
    public class DeviceRepository : GenericRepository<Device>, IDeviceRepository
    {
        private readonly AppDbContext _context;

        public DeviceRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<DeviceIncludeProperty?> GetDeviceWithPropertiesAsync(int id)
        {
            var device = await _context.Devices
                .Include(d => d.DevicePropertyValues)
                    .ThenInclude(dpv => dpv.Property)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null) return null;

            var v = device.DevicePropertyValues
                .Select(a => a.ToDevicePropertyDTO())
                .ToList();

            var b = device.ToDeviceDTO();

            return new DeviceIncludeProperty
            {
                DeviceDTO = b,
                PropertyDTOs = v
            };
        }

        public async Task<IEnumerable<Device>> GetAllDevicesAsync()
        {
            return await _context.Devices
                .Include(d => d.Category)
                .Include(d => d.DevicePropertyValues)
                    .ThenInclude(v => v.Property)
                .ToListAsync();
        }

        public async Task<Device> AddDeviceAsync(Device device)
        {
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();
            return device;
        }

        public async Task<Device> UpdateDeviceAsync(Device device)
        {
            _context.Devices.Update(device);
            await _context.SaveChangesAsync();
            return device;
        }

        public async Task<bool> DeleteDeviceAsync(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null) return false;

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();
            return true;
        }



    }
}
