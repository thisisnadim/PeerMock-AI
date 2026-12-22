using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Seeders
{
    public static class DemoDataSeeder
    {
        public static async Task SeedAsync(
            ApplicationDbContext context,
            Func<User, string> hashPassword,
            CancellationToken ct = default)
        {
            var company = await context.Set<Company>()
                .SingleOrDefaultAsync(
                    c => c.Name == "PeerMock Demo Company", ct);

            if (company == null)
            {
                company = new Company
                {
                    Name = "PeerMock Demo Company"
                };

                context.Set<Company>().Add(company);
            }

            await CreateUserAsync(
                context,
                "interviewer@peermock.test",
                "Demo Interviewer",
                "Interviewer",
                company.Id,
                hashPassword,
                ct);

            await CreateUserAsync(
                context,
                "candidate@peermock.test",
                "Demo Candidate",
                "Candidate",
                null,
                hashPassword,
                ct);

            await context.SaveChangesAsync(ct);
        }

        private static async Task CreateUserAsync(
            ApplicationDbContext context,
            string email,
            string displayName,
            string role,
            Guid? companyId,
            Func<User, string> hashPassword,
            CancellationToken ct)
        {
            var existing = await context.Set<User>()
                .SingleOrDefaultAsync(u => u.Email == email, ct);

            if (existing != null)
            {
                if (existing.Role != role ||
                    existing.CompanyId != companyId)
                {
                    throw new InvalidOperationException(
                        "Demo account conflicts with an existing user.");
                }

                return;
            }

            var user = new User
            {
                Email = email,
                Role = role,
                CompanyId = companyId
            };

            user.PasswordHash = hashPassword(user);

            var profile = new UserProfile
            {
                UserId = user.Id,
                DisplayName = displayName
            };

            var wallet = new Wallet
            {
                UserId = user.Id
            };

            context.Set<User>().Add(user);
            context.Set<UserProfile>().Add(profile);
            context.Set<Wallet>().Add(wallet);
        }
    }
}