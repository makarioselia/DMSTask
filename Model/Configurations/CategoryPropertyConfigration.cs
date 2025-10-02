using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Model
{
    public class CategoryPropertyConfiguration : IEntityTypeConfiguration<CategoryProperty>
    {
        public void Configure(EntityTypeBuilder<CategoryProperty> builder)
        {

            builder.HasKey(cp => cp.Id);

            builder.HasOne(cp => cp.Category)
                   .WithMany(c => c.CategoryProperties)
                   .HasForeignKey(cp => cp.CategoryId);

            builder.HasOne(cp => cp.Property)
                   .WithMany(p => p.CategoryProperties)
                   .HasForeignKey(cp => cp.PropertyId);
        }
    }
}
