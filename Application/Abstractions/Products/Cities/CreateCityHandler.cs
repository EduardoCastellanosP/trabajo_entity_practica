using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Abstractions.Products.Cities;
using AutoMapper;
using MediatR;
using Domain.Entities;
using Application.Interfaces;
namespace Application.Abstractions.Products.Cities
{
    public sealed class CreateCityHandler : IRequestHandler<CreateCity, int>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateCityHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<int> Handle(CreateCity req, CancellationToken ct)
    {
        if (await _uow.Cities.ExistsByNameAsync(req.Name, req.RegionId, ct))
            throw new InvalidOperationException("Ya existe una ciudad con ese nombre en la región.");

           var entity = _mapper.Map<City>(req);

        // asignar propiedades si corresponde.;..

        await _uow.Cities.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return entity.Id;
    }
}

}