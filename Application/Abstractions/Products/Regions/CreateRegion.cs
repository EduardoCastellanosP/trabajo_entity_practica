using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Abstractions.Products.Regions
{
  public sealed record CreateRegion(
    string Name,
    string Code,
    int CountryId
) : IRequest<int>;
}