using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByIdAsync(Guid id,
            CancellationToken ct)
        {
            return await _context.Set<User>()
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public async Task<User?> GetUserByEmailAsync(string email,
            CancellationToken ct)
        {
            return await _context.Set<User>()
                .FirstOrDefaultAsync(u => u.Email == email, ct);
        }

        public async Task<bool> EmailExistsAsync(string email,
            CancellationToken ct)
        {
            return await _context.Set<User>()
                .AnyAsync(u => u.Email == email, ct);
        }

        public async Task CreateUserAsync(User user, UserProfile profile,
            Wallet wallet, CancellationToken ct)
        {
            await _context.Set<User>().AddAsync(user, ct);
            await _context.Set<UserProfile>().AddAsync(profile, ct);
            await _context.Set<Wallet>().AddAsync(wallet, ct);

            await _context.SaveChangesAsync(ct);
        }

        public async Task<UserProfile?> GetProfileByUserIdAsync(Guid userId,
            CancellationToken ct)
        {
            return await _context.Set<UserProfile>()
                .FirstOrDefaultAsync(p => p.UserId == userId, ct);
        }

        public async Task UpdateProfileAsync(UserProfile profile,
            CancellationToken ct)
        {
            _context.Entry(profile)
                .Property(p => p.DisplayName)
                .IsModified = true;

            await _context.SaveChangesAsync(ct);
        }
    }
}
