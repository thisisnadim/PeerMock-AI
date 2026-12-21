using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class InterviewSlotConfiguration : IEntityTypeConfiguration<InterviewSlot>
    {
        public void Configure(EntityTypeBuilder<InterviewSlot> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.StartsAtUtc)
                .IsRequired();

            builder.HasOne<JobPosting>()
                .WithMany()
                .HasForeignKey(s => s.JobId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new { s.JobId, s.StartsAtUtc })
                .IsUnique();
        }
    }
}