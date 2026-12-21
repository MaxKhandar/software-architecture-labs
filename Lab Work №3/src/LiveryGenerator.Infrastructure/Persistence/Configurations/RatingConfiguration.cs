using LiveryGenerator.Domain.Projects;
using LiveryGenerator.Domain.Ratings;
using LiveryGenerator.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiveryGenerator.Infrastructure.Persistence.Configurations;

internal sealed class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable("ratings");
        builder.HasKey(r => new { r.ProjectId, r.UserId }); // одна оценка на пару «работа — пользователь»

        builder.Property(r => r.ProjectId).HasColumnName("project_id");
        builder.Property(r => r.UserId).HasColumnName("user_id");
        builder.Property(r => r.Score).HasColumnName("score");
        builder.Property(r => r.CreatedAt).HasColumnName("created_at");

        builder.HasOne<Project>().WithMany().HasForeignKey(r => r.ProjectId);
        builder.HasOne<User>().WithMany().HasForeignKey(r => r.UserId);
    }
}
