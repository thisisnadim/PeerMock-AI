using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using PeerMock.BLL.DTOs.Companies;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;

namespace PeerMock.BLL.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CompanyDto>> GetCompaniesAsync(
            CancellationToken ct)
        {
            var companies = await _repo.GetCompaniesAsync(ct);

            return _mapper.Map<IEnumerable<CompanyDto>>(companies);
        }
    }
}
