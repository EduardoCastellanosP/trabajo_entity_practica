using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetAllAsync(CancellationToken ct);
        Task<Country?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(Country country, CancellationToken ct);
        Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    }
}
