using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.DAL.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Company>> GetCompaniesAsync(
            CancellationToken ct)
        {
            return await _context.Set<Company>().ToListAsync(ct);
        }
    }
}
