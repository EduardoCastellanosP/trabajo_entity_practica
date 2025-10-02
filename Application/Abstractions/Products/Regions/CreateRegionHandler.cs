using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Abstractions.Products.Regions;
public sealed class CreateRegionHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<CreateRegion, int>
{
    public async Task<int> Handle(CreateRegion req, CancellationToken ct)
    {
    

        var entity = mapper.Map<Region>(req); // Usa el mapping CreateMap<CreateRegion, Region>()
        await uow.Regions.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        return entity.Id;
    }
}