using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Abstractions
{
  public interface IRegionRepository
{
    Task<IEnumerable<Region>> GetAllAsync(CancellationToken ct);
    Task<Region?> GetByIdAsync(int id, CancellationToken ct);
    Task AddAsync(Region region, CancellationToken ct);
    // Task<bool> ExistsByNameAsync(string name, CancellationToken ct); // opcional
}
}