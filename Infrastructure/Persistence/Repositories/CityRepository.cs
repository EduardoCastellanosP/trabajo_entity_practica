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
    public sealed class CityRepository(AppDbContext db) : ICityRepository
    {
        public async Task AddAsync(City city, CancellationToken ct = default)
        {
            db.Cities.Add(city);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<City>> GetAllAsync(CancellationToken ct = default)
        {
            return await db.Cities
                .AsNoTracking()
                .Include(c => c.Region)
                .OrderBy(c => c.Name)
                .ToListAsync(ct);
        }

        public Task<City?> GetByIdAsync(int id, CancellationToken ct = default)
            => db.Cities.AsNoTracking()
                .Include(c => c.Region)
                .FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<bool> ExistsByNameAsync(string name, int regionId, CancellationToken ct = default)
            => db.Cities.AsNoTracking()
                .AnyAsync(c => c.Name == name && c.RegionId == regionId, ct);
    }
}
