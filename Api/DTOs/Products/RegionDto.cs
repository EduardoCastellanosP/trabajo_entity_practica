using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products
{
    public record RegionDto(
    int Id,
    string Name,
    int CountryId
);

}