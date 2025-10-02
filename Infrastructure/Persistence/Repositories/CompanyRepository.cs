using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public sealed class CompanyRepository(AppDbContext db) : ICompanyRepository
    {
        public async Task AddAsync(Company company, CancellationToken ct = default)
        {
            db.Companies.Add(company);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Company>> GetAllAsync(CancellationToken ct = default)
        {
            return await db.Companies
                .AsNoTracking()
                .Include(c => c.City)
                .OrderBy(c => c.Name)
                .ToListAsync(ct);
        }

        public Task<Company?> GetByIdAsync(int id, CancellationToken ct = default)
            => db.Companies.AsNoTracking()
                .Include(c => c.City)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<bool> ExistsByUkNiuAsync(string ukNiu, CancellationToken ct = default)
            => db.Companies.AsNoTracking().AnyAsync(c => c.UkNiu == ukNiu, ct);
    }
}
