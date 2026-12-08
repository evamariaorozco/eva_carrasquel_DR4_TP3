using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CityBreaks.Web.Models;

namespace CityBreaks.Web.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(c => c.CountryName).IsRequired().HasMaxLength(100).HasColumnName("country_name");
        builder.HasMany(c => c.Cities)
               .WithOne(c => c.Country)
               .HasForeignKey(c => c.CountryId)
               .OnDelete(DeleteBehavior.Cascade);
               builder.HasData(
            new Country { Id = 1, CountryCode = "BR", CountryName = "Brasil" },
            new Country { Id = 2, CountryCode = "PT", CountryName = "Portugal" },
            new Country { Id = 3, CountryCode = "VE", CountryName = "Venezuela"}
        );
    }
}