using Data;
using Microsoft.EntityFrameworkCore;
using Model;
using Repository.InterFace;

namespace Repository
{
    public class PropertyRepository : GenericRepository<DeviceProperty>, IPropertyRepository
    {
        private readonly AppDbContext _context;

        public PropertyRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<DeviceProperty> AddPropertyAsync(DeviceProperty property)
        {
            _context.Properties.Add(property);
            return property; // الحفظ هيكون من UnitOfWork
        }

        public async Task<bool> DeletePropertyAsync(int id)
        {
            var prop = await _context.Properties.FindAsync(id);
            if (prop == null)
                return false;

            _context.Properties.Remove(prop);
            return true; // الحفظ هيكون من UnitOfWork
        }

        public async Task<List<DeviceProperty>> GetAllPropertiesAsync()
        {
            return await _context.Properties.ToListAsync();
        }

        public async Task<DeviceProperty?> GetPropertyAsync(int id)
        {
            return await _context.Properties.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<DeviceProperty?> UpdatePropertyAsync(DeviceProperty property)
        {
            var existing = await _context.Properties.FindAsync(property.Id);
            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(property);
            return existing; // الحفظ من UnitOfWork
        }

        public async Task<List<DeviceProperty>> GetPropertiesByCategoryIdAsync(int categoryId)
        {
            return await _context.CategoryProperties
                .Where(cp => cp.CategoryId == categoryId)
                .Select(cp => cp.Property)
                .ToListAsync();
        }
    }
}
