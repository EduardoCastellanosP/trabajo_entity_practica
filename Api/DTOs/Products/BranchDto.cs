using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products
{
    public record BranchDto(
    int Id,
    int Numbercomercial,
    string Email,
    string ContactName,
    string Address,
    string Phone,
    int CityId,
    int CompanyId
);
}