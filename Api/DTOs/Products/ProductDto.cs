using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products
{
   public record ProductDto(Guid Id,string Name,string Sku,decimal Price,int Stock,DateTime CreatedAt);
}