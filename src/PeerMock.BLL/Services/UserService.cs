using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using PeerMock.BLL.DTOs.Users;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;

namespace PeerMock.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<UserDto> GetUserByIdAsync(Guid userId,
            CancellationToken ct)
        {
            var user = await _repo.GetUserByIdAsync(userId, ct);

            if (user == null)
            {
                throw new KeyNotFoundException("User not found");
            }

            var profile = await _repo.GetProfileByUserIdAsync(userId, ct);

            var userDto = _mapper.Map<UserDto>(user);

            if (profile != null)
            {
                userDto.UserProfile = _mapper.Map<ProfileDto>(profile);
            }

            return userDto;
        }

        public async Task<ProfileDto> UpdateProfileAsync(Guid userId,
            UpdateProfileDto dto, CancellationToken ct)
        {
            var profile = await _repo.GetProfileByUserIdAsync(userId, ct);

            if (profile == null)
            {
                throw new KeyNotFoundException("Profile not found");
            }

            profile.DisplayName = dto.DisplayName.Trim();

            await _repo.UpdateProfileAsync(profile, ct);

            return _mapper.Map<ProfileDto>(profile);
        }
    }
}
