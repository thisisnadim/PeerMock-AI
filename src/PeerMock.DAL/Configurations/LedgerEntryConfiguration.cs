using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Configurations
{
    public class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
    {
        public void Configure(EntityTypeBuilder<LedgerEntry> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.EvaluationId)
                .IsUnique();

            builder.HasOne<Wallet>()
                .WithMany()
                .HasForeignKey(e => e.WalletId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Evaluation>()
                .WithOne()
                .HasForeignKey<LedgerEntry>(e => e.EvaluationId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
