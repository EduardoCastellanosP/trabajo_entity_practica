using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Abstractions
{
    public interface IBranchRepository
    {
        Task<IEnumerable<Branch>> GetAllAsync(CancellationToken ct);
        Task<Branch?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(Branch branch, CancellationToken ct);
        Task<bool> ExistsByNameAsync(string name, int companyId, CancellationToken ct);
    }
}
