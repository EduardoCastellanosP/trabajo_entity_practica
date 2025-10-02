using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Abstractions.Products.Cities
{
   public sealed record CreateCity(string Name, int RegionId) : IRequest<int>;

}