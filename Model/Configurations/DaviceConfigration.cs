using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Model
{
    public class DeviceConfiguration : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(d => d.AcquisitionDate)
                   .IsRequired();

            builder.Property(d => d.Memo)
                   .HasMaxLength(500);

            builder.HasOne(d => d.Category)
                   .WithMany(c => c.Devices)
                   .HasForeignKey(d => d.CategoryId);

            builder.HasMany(d => d.DevicePropertyValues)
                   .WithOne(dpv => dpv.Device)
                   .HasForeignKey(dpv => dpv.DeviceId);

            builder.HasIndex(d => d.Name);

            builder.HasIndex(d => d.CategoryId);

            builder.HasIndex(d => d.AcquisitionDate);
        }
    }
}
