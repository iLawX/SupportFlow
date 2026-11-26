using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportFlow.Domain.Categories;

namespace SupportFlow.Infrastructure.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(e => e.Id);

        // Indexes
        builder.HasIndex(e => e.Name, "UQ_Categories_Name")
            .IsUnique();

        // Properties
        builder.Property(e => e.Name)
            .HasMaxLength(60);
    }
}