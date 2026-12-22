using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class EvaluationConfiguration : IEntityTypeConfiguration<Evaluation>
    {
        public void Configure(EntityTypeBuilder<Evaluation> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Score)
                .IsRequired();

            builder.Property(e => e.Feedback)
                .IsRequired()
                .HasMaxLength(2000);

            builder.HasOne<Submission>()
                .WithOne()
                .HasForeignKey<Evaluation>(e => e.SubmissionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.InterviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Evaluation_Score",
                "\"Score\" >= 0 AND \"Score\" <= 100"));
        }
    }
}
