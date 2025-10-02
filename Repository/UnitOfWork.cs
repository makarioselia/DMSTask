using Data;
using Repository.InterFace;

namespace Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ICategoryRepository Categories { get; private set; }
        public IPropertyRepository Properties { get; private set; }
        public IDeviceRepository Devices { get; private set; }
        public IDevicePropertyValueRepository DevicePropertyValues { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Categories = new CategoryRepository(context);
            Properties = new PropertyRepository(context);
            Devices = new DeviceRepository(context);
            DevicePropertyValues = new DevicePropertyValueRepository(context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
