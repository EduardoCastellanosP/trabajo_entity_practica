using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products;

   public record CompanyDto(int Id, string Name,string UKNIN ,string Address, int CityId, string Email);
