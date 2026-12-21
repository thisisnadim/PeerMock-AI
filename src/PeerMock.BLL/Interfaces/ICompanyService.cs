using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PeerMock.BLL.DTOs.Companies;

namespace PeerMock.BLL.Interfaces
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyDto>> GetCompaniesAsync(
            CancellationToken ct);
    }
}
