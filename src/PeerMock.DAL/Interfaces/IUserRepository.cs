using System;
using System.Threading;
using System.Threading.Tasks;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByIdAsync(Guid id, CancellationToken ct);

        Task<User?> GetUserByEmailAsync(string email, CancellationToken ct);

        Task<bool> EmailExistsAsync(string email, CancellationToken ct);

        Task CreateUserAsync(User user, UserProfile profile,
            Wallet wallet, CancellationToken ct);

        Task<UserProfile?> GetProfileByUserIdAsync(Guid userId,
            CancellationToken ct);

        Task UpdateProfileAsync(UserProfile profile, CancellationToken ct);
    }
}
