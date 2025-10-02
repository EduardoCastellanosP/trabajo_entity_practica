using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public sealed class BranchRepository(AppDbContext db) : IBranchRepository
    {
        public async Task AddAsync(Branch branch, CancellationToken ct = default)
        {
            db.Branches.Add(branch);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Branch>> GetAllAsync(CancellationToken ct = default)
        {
            return await db.Branches
                .AsNoTracking()
                .Include(b => b.City)
                .Include(b => b.Company)
                .OrderBy(b => b.Numbercomercial)
                .ToListAsync(ct);
        }

        public Task<Branch?> GetByIdAsync(int id, CancellationToken ct = default)
            => db.Branches.AsNoTracking()
                .Include(b => b.City)
                .Include(b => b.Company)
                .FirstOrDefaultAsync(b => b.Id == id, ct);

        public Task<bool> ExistsByNameAsync(string name, int companyId, CancellationToken ct = default)
            => db.Branches.AsNoTracking()
                .AnyAsync(b => b.Numbercomercial == name && b.CompanyId == companyId, ct);
    }
}
