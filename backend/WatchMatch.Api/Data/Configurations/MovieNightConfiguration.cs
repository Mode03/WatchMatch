using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchMatch.Api.Entities;

namespace WatchMatch.Api.Data.Configurations;

public class MovieNightConfiguration : IEntityTypeConfiguration<MovieNight>
{
    public void Configure(EntityTypeBuilder<MovieNight> builder)
    {
        builder.HasKey(mn => mn.Id);

        builder.Property(mn => mn.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(mn => mn.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(mn => mn.SelectedMovieCandidate)
            .WithMany()
            .HasForeignKey(mn => mn.SelectedMovieCandidateId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}