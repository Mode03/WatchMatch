using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Data.Configurations;

public class MovieGroupConfiguration : IEntityTypeConfiguration<MovieGroup>
{
    public void Configure(EntityTypeBuilder<MovieGroup> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasOne(g => g.CreatedBy)
            .WithMany(u => u.CreatedGroups)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
