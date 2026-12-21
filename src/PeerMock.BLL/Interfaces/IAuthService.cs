using System.Threading;
using System.Threading.Tasks;
using PeerMock.BLL.DTOs.Auth;

namespace PeerMock.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<RegisterResponseDto> RegisterAsync(RegisterDto dto,
            CancellationToken ct);

        Task<LoginResponseDto> LoginAsync(LoginDto dto,
            CancellationToken ct);
    }
}
