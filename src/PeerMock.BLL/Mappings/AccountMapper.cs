using AutoMapper;
using PeerMock.BLL.DTOs.Auth;
using PeerMock.BLL.DTOs.Users;
using PeerMock.BLL.DTOs.Companies;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Mappings
{
    public class AccountMapper : Profile
    {
        public AccountMapper()
        {
            CreateMap<User, RegisterResponseDto>();

            CreateMap<User, UserDto>()
                .ForMember(dest => dest.UserProfile,
                    opt => opt.Ignore());

            CreateMap<UserProfile, ProfileDto>();

            CreateMap<Company, CompanyDto>();
        }
    }
}
