using LiveryGenerator.Domain.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiveryGenerator.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.OwnerId).HasColumnName("owner_id");
        builder.Property(p => p.Title).HasColumnName("title").HasMaxLength(80);
        builder.Property(p => p.Visibility).HasColumnName("visibility")
            .HasConversion(v => v == ProjectVisibility.Published ? "published" : "private",
                           s => s == "published" ? ProjectVisibility.Published : ProjectVisibility.Private);
        builder.Property(p => p.HiddenAt).HasColumnName("hidden_at");
        builder.Property(p => p.RatingSum).HasColumnName("rating_sum");
        builder.Property(p => p.RatingCount).HasColumnName("rating_count");
        builder.Property(p => p.EnteredTop100At).HasColumnName("entered_top100_at");

        // Вычисляемые свойства в базе не хранятся.
        builder.Ignore(p => p.AverageRating);
        builder.Ignore(p => p.IsInCatalog);

        // Оптимистическая блокировка по системному столбцу PostgreSQL xmin:
        // если две оценки одновременно меняют rating_sum, вторая получит конфликт, а не затрёт первую.
        builder.Property<uint>("Version")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}
