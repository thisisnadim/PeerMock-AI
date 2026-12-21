using System;
using System.Collections.Generic;
using System.Text;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface ICompanyRepository
    {
        Task<IEnumerable<Company>> GetCompanies();

    }
}
