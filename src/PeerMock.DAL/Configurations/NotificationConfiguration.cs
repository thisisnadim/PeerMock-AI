using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(n => n.Id);

            builder.HasIndex(n => n.EvaluationId)
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Evaluation>()
                .WithOne()
                .HasForeignKey<Notification>(n => n.EvaluationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
