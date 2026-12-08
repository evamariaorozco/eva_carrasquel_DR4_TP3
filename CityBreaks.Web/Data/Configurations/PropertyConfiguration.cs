using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100).HasColumnName("property_name");
        builder.HasData(
            new Property { Id = 1, Name = "Hotel Copacabana", PricePerNight = 350.00m, CityId = 1 },
            new Property { Id = 2, Name = "Hotel Azulejo", PricePerNight = 500.00m, CityId = 2 },
            new Property { Id = 3, Name = "Hotel Pestana", PricePerNight = 200.00m, CityId = 3 }
        );
    }
}