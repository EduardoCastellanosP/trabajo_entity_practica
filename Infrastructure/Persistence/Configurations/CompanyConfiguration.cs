using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
               .IsRequired()
               .HasColumnType("varchar(50)");

        builder.Property(p => p.UkNiu)
            .HasColumnType("varchar(50)");

        builder.Property(p => p.Address)
            .HasColumnType("varchar(100)");

        builder.Property(p => p.CityId)
            .IsRequired()
            .HasColumnType("integer");
            
        builder.Property(p => p.Email)
            .HasColumnType("varchar(100)");

       

    }
}
