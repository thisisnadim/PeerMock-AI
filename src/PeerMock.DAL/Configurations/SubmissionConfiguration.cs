using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
    {
        public void Configure(EntityTypeBuilder<Submission> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Answer)
                .IsRequired()
                .HasMaxLength(8000);

            builder.HasOne<InterviewBooking>()
                .WithOne()
                .HasForeignKey<Submission>(s => s.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Question>()
                .WithMany()
                .HasForeignKey(s => s.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
