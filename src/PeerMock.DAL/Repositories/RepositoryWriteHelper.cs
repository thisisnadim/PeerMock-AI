using Microsoft.EntityFrameworkCore;
using Npgsql;
using PeerMock.DAL.Data;

namespace PeerMock.DAL.Repositories
{
    internal static class RepositoryWriteHelper
    {
        public static async Task<bool> TrySaveAsync(
            ApplicationDbContext context,
            CancellationToken ct)
        {
            try
            {
                await context.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
            catch (DbUpdateException ex) when
                (ex.InnerException is PostgresException pg &&
                 (pg.SqlState == PostgresErrorCodes.UniqueViolation ||
                  pg.SqlState == PostgresErrorCodes.ForeignKeyViolation))
            {
                return false;
            }
        }
    }
}