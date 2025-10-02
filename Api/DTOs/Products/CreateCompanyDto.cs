using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products
{
    public record CreateCompanyDto(string Name,string UKNiu ,string Address, int CityId, string Email);
}