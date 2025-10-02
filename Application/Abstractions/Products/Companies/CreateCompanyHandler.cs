using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Application.Abstractions.Products.Companies;
using Domain.Entities;

namespace Application.Abstractions.Products.Companies;

   public sealed class CreateCompanyHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<CreateCompany, int>
{
    public async Task<int> Handle(CreateCompany req, CancellationToken ct)
    {
        // Unicidad por UkNiu (NIT)
        if (await uow.Companies.ExistsByUkNiuAsync(req.UkNiu, ct))
            throw new InvalidOperationException("Ya existe una compañía con ese UkNiu.");

        var entity = mapper.Map<Company>(req); // requiere CreateMap<CreateCompany, Company>()
        await uow.Companies.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        return entity.Id; // int autoincremental
    }
}