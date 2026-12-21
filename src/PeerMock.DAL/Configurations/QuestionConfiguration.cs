using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.Id);

            builder.Property(q => q.Prompt)
                .IsRequired()
                .HasMaxLength(2000);

            builder.HasOne<JobPosting>()
                .WithMany()
                .HasForeignKey(q => q.JobId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
