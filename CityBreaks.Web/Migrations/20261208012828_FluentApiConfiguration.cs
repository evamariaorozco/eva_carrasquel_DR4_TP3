using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CityBreaks.Web.Migrations
{
    /// <inheritdoc />
    public partial class FluentApiConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Properties",
                newName: "property_name");

            migrationBuilder.RenameColumn(
                name: "CountryName",
                table: "Countries",
                newName: "country_name");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Cities",
                newName: "city_name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "property_name",
                table: "Properties",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "country_name",
                table: "Countries",
                newName: "CountryName");

            migrationBuilder.RenameColumn(
                name: "city_name",
                table: "Cities",
                newName: "Name");
        }
    }
}
