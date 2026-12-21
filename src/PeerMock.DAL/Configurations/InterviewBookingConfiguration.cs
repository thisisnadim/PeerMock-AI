using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class InterviewBookingConfiguration : IEntityTypeConfiguration<InterviewBooking>
    {
        public void Configure(EntityTypeBuilder<InterviewBooking> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.Status)
                .IsRequired()
                .HasMaxLength(20)
                .IsConcurrencyToken();

            builder.HasOne<InterviewSlot>()
                .WithMany()
                .HasForeignKey(b => b.SlotId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(b => b.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => b.SlotId)
                .IsUnique()
                .HasFilter("\"Status\" <> 'Cancelled'");
        }
    }
}