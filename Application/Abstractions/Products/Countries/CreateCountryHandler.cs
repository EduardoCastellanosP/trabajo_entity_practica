using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using Domain.Entities;
using Application.Abstractions.Products;

namespace Application.Abstractions.Products.Countries
{
   public sealed class CreateCountryHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<CreateCountry, int>
{
    public async Task<int> Handle(CreateCountry req, CancellationToken ct)
    {
        // Evitar duplicados por ISO (ej: CO, US, ES)
       

        var entity = mapper.Map<Country>(req); // requiere CreateMap<CreateCountry, Country>()
        await uow.Countries.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        return entity.Id; // int autoincremental
    }
}
}