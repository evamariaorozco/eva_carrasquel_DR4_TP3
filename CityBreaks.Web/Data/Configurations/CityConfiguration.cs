using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100).HasColumnName("city_name");
        builder.HasData(
            new City { Id = 1, Name = "Rio de Janeiro", CountryId = 1 },
            new City { Id = 2, Name = "Lisboa", CountryId = 2 },
            new City { Id = 3, Name = "Caracas", CountryId = 3 }
        );
    }
}