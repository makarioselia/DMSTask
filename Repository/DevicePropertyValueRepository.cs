using Data;
using Microsoft.EntityFrameworkCore;
using Model;
using Repository.InterFace;

namespace Repository
{
    public class DevicePropertyValueRepository : IDevicePropertyValueRepository
    {
        private readonly AppDbContext _context;

        public DevicePropertyValueRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DevicePropertyValue> AddDevicePropertyValueAsync(DevicePropertyValue dpv)
        {
            _context.DevicePropertyValues.Add(dpv);
            return dpv; // الحفظ من UnitOfWork
        }

        public async Task<bool> DeleteDevicePropertyValueAsync(int id)
        {
            var dpv = await _context.DevicePropertyValues.FindAsync(id);
            if (dpv == null) return false;

            _context.DevicePropertyValues.Remove(dpv);
            return true; // الحفظ من UnitOfWork
        }

        public async Task<IEnumerable<DevicePropertyValue>> GetAllDevicePropertyValuesAsync()
        {
            return await _context.DevicePropertyValues.ToListAsync();
        }

        public async Task<DevicePropertyValue?> GetDevicePropertyValueAsync(int id)
        {
            return await _context.DevicePropertyValues.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<DevicePropertyValue>> GetDevicePropertiesAsync(int deviceId)
        {
            return await _context.DevicePropertyValues
                .Where(d => d.DeviceId == deviceId)
                .Include(d => d.Property)
                .ToListAsync();
        }

        public async Task<DevicePropertyValue?> UpdateDevicePropertyValueAsync(DevicePropertyValue dpv)
        {
            var existing = await _context.DevicePropertyValues.FindAsync(dpv.Id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(dpv);
            return existing; // الحفظ من UnitOfWork
        }
    }
}
