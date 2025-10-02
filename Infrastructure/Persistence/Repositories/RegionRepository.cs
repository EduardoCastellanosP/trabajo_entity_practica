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
    public sealed class RegionRepository(AppDbContext db) : IRegionRepository
    {
        public async Task AddAsync(Region region, CancellationToken ct = default)
        {
            db.Regions.Add(region);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Region>> GetAllAsync(CancellationToken ct = default)
        {
            return await db.Regions
                .AsNoTracking()
                .Include(r => r.Country)
                .OrderBy(r => r.Name)
                .ToListAsync(ct);
        }

        public Task<Region?> GetByIdAsync(int id, CancellationToken ct = default)
            => db.Regions.AsNoTracking()
                .Include(r => r.Country)
                .FirstOrDefaultAsync(r => r.Id == id, ct);

        public Task<bool> ExistsByNameAsync(string name, int countryId, CancellationToken ct = default)
            => db.Regions.AsNoTracking()
                .AnyAsync(r => r.Name == name && r.CountryId == countryId, ct);
    }
}
