using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Model
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {

            builder.HasKey(c => c.Id);

            builder.Property(c => c.CategoryName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasMany(c => c.CategoryProperties)
                   .WithOne(cp => cp.Category)
                   .HasForeignKey(cp => cp.CategoryId);

            builder.HasMany(c => c.Devices)
                   .WithOne(d => d.Category)
                   .HasForeignKey(d => d.CategoryId);

            builder.HasIndex(c => c.CategoryName).IsUnique();
        }
    }
}
