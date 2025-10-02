using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Model
{
    public class PropertyConfiguration : IEntityTypeConfiguration<DeviceProperty>
    {
        public void Configure(EntityTypeBuilder<DeviceProperty> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Type)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(p => p.IsRequired)
                   .IsRequired();

            builder.HasMany(p => p.CategoryProperties)
                   .WithOne(cp => cp.Property)
                   .HasForeignKey(cp => cp.PropertyId);

            builder.HasIndex(p => p.Name).IsUnique();

            builder.HasIndex(p => new { p.Name, p.Type });
        }
    }
}
