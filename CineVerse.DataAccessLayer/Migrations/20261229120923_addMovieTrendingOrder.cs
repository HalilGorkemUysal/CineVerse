using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineVerse.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class addMovieTrendingOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MovieTrendingOrder",
                table: "Movies",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MovieTrendingOrder",
                table: "Movies");
        }
    }
}
