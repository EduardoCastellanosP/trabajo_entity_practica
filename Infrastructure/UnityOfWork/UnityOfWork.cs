using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;                 
using Application.Interfaces;
using Infrastructure.Persistence;              
using Infrastructure.Persistence.Repositories; 
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.UnityOfWork
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // Campos privados para lazy-init de repos
        private ICompanyRepository? _companyRepository;
        private IBranchRepository?  _branchRepository;
        private ICityRepository?    _cityRepository;
        private IRegionRepository?  _regionRepository;
        private ICountryRepository? _countryRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        // Exposición de repos (lazy)
        public ICompanyRepository Companies  => _companyRepository  ??= new CompanyRepository(_context);
        public IBranchRepository  Branches   => _branchRepository   ??= new BranchRepository(_context);
        public ICityRepository    Cities     => _cityRepository     ??= new CityRepository(_context);
        public IRegionRepository  Regions    => _regionRepository   ??= new RegionRepository(_context);
        public ICountryRepository Countries  => _countryRepository  ??= new CountryRepository(_context);

        // Guardar cambios (una sola puerta de entrada)
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _context.SaveChangesAsync(ct);

        // Ejecutar operaciones con transacción
        public async Task ExecuteTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken ct = default)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                await operation(ct);
                await _context.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
