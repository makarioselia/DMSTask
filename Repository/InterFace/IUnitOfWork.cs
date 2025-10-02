namespace Repository.InterFace
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        IPropertyRepository Properties { get; }
        IDeviceRepository Devices { get; }
        IDevicePropertyValueRepository DevicePropertyValues { get; }

        Task<int> SaveAsync();
    }
}
