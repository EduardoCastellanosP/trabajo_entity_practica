using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Abstractions
{
     public interface ICityRepository
    {
        Task<IEnumerable<City>> GetAllAsync(CancellationToken ct);
        Task<City?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(City city, CancellationToken ct);
        Task<bool> ExistsByNameAsync(string name, int regionId, CancellationToken ct);
    }
}