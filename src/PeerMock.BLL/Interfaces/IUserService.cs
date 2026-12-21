using System;
using System.Threading;
using System.Threading.Tasks;
using PeerMock.BLL.DTOs.Users;

namespace PeerMock.BLL.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(Guid userId,
            CancellationToken ct);

        Task<ProfileDto> UpdateProfileAsync(Guid userId,
            UpdateProfileDto dto, CancellationToken ct);
    }
}
