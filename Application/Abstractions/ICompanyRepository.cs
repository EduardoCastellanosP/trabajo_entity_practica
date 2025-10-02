using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface ICompanyRepository
    {
        Task<IEnumerable<Company>> GetAllAsync(CancellationToken ct);
        Task<Company?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(Company company, CancellationToken ct);
        Task<bool> ExistsByUkNiuAsync(string ukNiu, CancellationToken ct);
    }
}
