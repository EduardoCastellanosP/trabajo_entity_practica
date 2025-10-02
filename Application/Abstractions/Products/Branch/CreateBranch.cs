using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Abstractions.Products.Branch;

public sealed record CreateBranch(
    string NumberComercial,
    string Address,
    string Email,
    string ContactName,
    string Phone,
    int CityId,
    int CompanyId
) : IRequest<int>;