using System;
using System.Collections.Generic;
using System.Text;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserById(Guid id);

        Task<User?> GetUserByEmail(string email);

        Task<bool> EmailExists(string email);

        Task CreateUser(User user, UserProfile profile, Wallet wallet);
    }
}
