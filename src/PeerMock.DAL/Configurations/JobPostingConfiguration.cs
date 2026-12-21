using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class JobPostingConfiguration : IEntityTypeConfiguration<JobPosting>
    {
        public void Configure(EntityTypeBuilder<JobPosting> builder)
        {
            builder.HasKey(j => j.Id);

            builder.Property(j => j.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(j => j.Track)
                .IsRequired()
                .HasMaxLength(80);

            builder.HasOne<Company>()
                .WithMany()
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(j => j.InterviewerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(j => j.Track);
        }
    }
}