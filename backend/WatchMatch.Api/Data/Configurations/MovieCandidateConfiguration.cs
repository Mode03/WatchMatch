using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Data.Configurations;

public class MovieCandidateConfiguration : IEntityTypeConfiguration<MovieCandidate>
{
    public void Configure(EntityTypeBuilder<MovieCandidate> builder)
    {
        builder.HasKey(mc => mc.Id);

        builder.HasIndex(mc => new
        {
            mc.MovieNightId,
            mc.TmdbMovieId
        }).IsUnique();

        builder.HasOne(mc => mc.MovieNight)
            .WithMany(mn => mn.Candidates)
            .HasForeignKey(mc => mc.MovieNightId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mc => mc.AddedBy)
            .WithMany()
            .HasForeignKey(mc => mc.AddedById)
            .OnDelete(DeleteBehavior.SetNull);
    }
}