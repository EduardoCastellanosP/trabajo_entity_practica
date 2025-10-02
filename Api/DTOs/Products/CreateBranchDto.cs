using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products
{
     public record CreateBranchDto(
        string NumberComercial,
        string Address,
        string Email,
        string ContactName,
        string Phone,
        int CityId,
        int CompanyId
    );
}