using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Abstractions.Products.Companies
{
    
public sealed record CreateCompany(
    string Name,
    string UkNiu,
    string Address,
    int CityId,
    string Email
) : IRequest<int>;
}