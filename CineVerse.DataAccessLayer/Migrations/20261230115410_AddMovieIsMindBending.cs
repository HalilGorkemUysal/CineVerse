using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineVerse.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMovieIsMindBending : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MovieIsMindBending",
                table: "Movies",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MovieIsMindBending",
                table: "Movies");
        }
    }
}
