using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineMagic.Database.Migrations
{
    /// <inheritdoc />
    public partial class genreremovedfrommovie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Genre",
                table: "Movie");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Genre",
                table: "Movie",
                type: "longtext",
                nullable: false);
        }
    }
}
