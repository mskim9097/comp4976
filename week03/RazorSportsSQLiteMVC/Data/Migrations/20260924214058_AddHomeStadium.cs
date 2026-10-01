using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RazorSports.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeStadium : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HomeStadium",
                table: "Teams",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Blackhawks",
                column: "HomeStadium",
                value: "United Center");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Canucks",
                column: "HomeStadium",
                value: "Rogers Arena");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Ducks",
                column: "HomeStadium",
                value: "Honda Center");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Flames",
                column: "HomeStadium",
                value: "Scotiabank Saddledome");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Leafs",
                column: "HomeStadium",
                value: "Scotiabank Arena");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Lightening",
                column: "HomeStadium",
                value: "Amalie Arena");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Oilers",
                column: "HomeStadium",
                value: "Rogers Place");

            migrationBuilder.UpdateData(
                table: "Teams",
                keyColumn: "TeamName",
                keyValue: "Sharks",
                column: "HomeStadium",
                value: "SAP Center");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HomeStadium",
                table: "Teams");
        }
    }
}
