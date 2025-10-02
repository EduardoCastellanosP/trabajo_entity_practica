using Api.Mappings;                      // MappingProfile, ProductProfile
using Application.Interfaces;            // IUnitOfWork + I*Repository  (ajusta si tu namespace es Application.Abstractions)
using Infrastructure.Persistence.Repositories;
using Infrastructure.UnityOfWork;        // UnitOfWork
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Application.Abstractions;

namespace Api.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static void ConfigureCors(this IServiceCollection services) =>
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader());
            });

        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

          
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IBranchRepository, BranchRepository>();
            services.AddScoped<IRegionRepository, RegionRepository>();
            services.AddScoped<ICityRepository, CityRepository>();
            services.AddScoped<ICountryRepository, CountryRepository>();

           
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
            services.AddValidatorsFromAssembly(typeof(Program).Assembly);
            services.AddAutoMapper(
                typeof(MappingProfile).Assembly // tus mapas entidad -> DTO y commands -> entidad
            );

            return services;
        }
    }
}
