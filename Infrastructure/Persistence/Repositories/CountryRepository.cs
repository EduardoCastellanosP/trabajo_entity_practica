using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public sealed class CountryRepository(AppDbContext db) : ICountryRepository
    {
        public async Task AddAsync(Country country, CancellationToken ct = default)
        {
            db.Countries.Add(country);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Country>> GetAllAsync(CancellationToken ct = default)
        {
            return await db.Countries
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync(ct);
        }

        public Task<Country?> GetByIdAsync(int id, CancellationToken ct = default)
            => db.Countries.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

        public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
            => db.Countries.AsNoTracking().AnyAsync(c => c.Name == name, ct);
    }
}
