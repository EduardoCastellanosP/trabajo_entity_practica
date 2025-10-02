using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.DTOs.Products
{
   public record CountryDto(
    int Id,
    string Name
);
}