using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Interfaces
{
    public interface ICompanyRepository
    {
        Task<IEnumerable<Company>> GetCompaniesAsync(CancellationToken ct);
    }
}
