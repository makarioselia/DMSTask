using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Model
{
    public class DevicePropertyValueConfiguration : IEntityTypeConfiguration<DevicePropertyValue>
    {
        public void Configure(EntityTypeBuilder<DevicePropertyValue> builder)
        {
            builder.HasKey(dpv => dpv.Id);

            builder.Property(dpv => dpv.Value)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.HasOne(dpv => dpv.Device)
                   .WithMany(d => d.DevicePropertyValues)
                   .HasForeignKey(dpv => dpv.DeviceId);

            builder.HasOne(dpv => dpv.Property)
                   .WithMany()
                   .HasForeignKey(dpv => dpv.PropertyId);

            builder.HasIndex(dpv => dpv.PropertyId);

            builder.HasIndex(dpv => dpv.DeviceId);

            builder.HasIndex(dpv => dpv.Value);
        }
    }
}
