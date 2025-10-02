using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;

namespace Application.Abstractions.Products.Branch;

   public sealed class CreateBranchHandler(IUnitOfWork uow, IMapper mapper)
    : IRequestHandler<CreateBranch, int>
{
    public async Task<int> Handle(CreateBranch req, CancellationToken ct)
    {
        // ⚠️ Ejemplo de validación opcional: evitar duplicados por nombre comercial dentro de la misma compañía
        if (await uow.Branches.ExistsByNameAsync(req.NumberComercial, req.CompanyId, ct))
            throw new InvalidOperationException("Ya existe una sucursal con ese nombre comercial en la compañía.");

        var entity = mapper.Map<Domain.Entities.Branch>(req); // Usa el mapping CreateMap<CreateBranch, Branch>()
        await uow.Branches.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        return entity.Id;
    }
}