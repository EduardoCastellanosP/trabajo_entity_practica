using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Api.DTOs.Products;

    public sealed record CreateCountryDto(
    
        string Name
    
) : IRequest<int>;