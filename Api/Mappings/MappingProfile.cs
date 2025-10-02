using AutoMapper;
using Domain.Entities;
using Api.DTOs.Products;
using Application.Abstractions.Products.Branch;
using Application.Abstractions.Products.Companies;
using Application.Abstractions.Products.Cities;
using Application.Abstractions.Products.Regions;
using Application.Abstractions.Products.Countries;

namespace Api.Mappings;

   public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Salida: entidades → DTOs
        CreateMap<Company, CompanyDto>();
        CreateMap<Branch, BranchDto>();
        CreateMap<Region, RegionDto>();
        CreateMap<City, CityDto>();
        CreateMap<Country, CountryDto>();

        // Entrada: Commands → Entidades
        CreateMap<CreateCompany, Company>();
        CreateMap<CreateCity, City>();
        CreateMap<CreateRegion, Region>();
        CreateMap<CreateBranch, Branch>();
        CreateMap<CreateCountry, Country>();

        // Entrada: DTOs → Commands
        CreateMap<CreateCompanyDto, CreateCompany>();
        CreateMap<CreateCityDto, CreateCity>();
        CreateMap<CreateRegionDto, CreateRegion>();
        CreateMap<CreateBranchDto, CreateBranch>();
        CreateMap<CreateCountryDto, CreateCountry>();
        
    }
}
