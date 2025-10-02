using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Abstractions.Products.Countries
{
    public sealed record CreateCountry(
    string Name
) : IRequest<int>;
}