using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Abstractions
{
    public interface IUnitOfWork
    {
    
        ICountryRepository Countries { get; }
        ICityRepository Cities { get; }
        ICompanyRepository Companies { get; }
        IBranchRepository Branches { get; }

        IRegionRepository Regions { get; }



        Task<int> SaveChangesAsync(CancellationToken ct = default);

        Task ExecuteTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default);
    }
}