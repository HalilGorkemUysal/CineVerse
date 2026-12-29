using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineVerse.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMovieIsEditorsPick : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MovieIsEditorsPick",
                table: "Movies",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MovieIsEditorsPick",
                table: "Movies");
        }
    }
}
