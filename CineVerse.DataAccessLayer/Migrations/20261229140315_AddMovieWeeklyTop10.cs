using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineVerse.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMovieWeeklyTop10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MovieIsWeeklyTop10",
                table: "Movies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MovieWeeklyTop10Order",
                table: "Movies",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MovieIsWeeklyTop10",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "MovieWeeklyTop10Order",
                table: "Movies");
        }
    }
}
