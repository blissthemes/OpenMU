using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MUnique.OpenMU.Persistence.EntityFramework.Migrations
{
    /// <inheritdoc />
    public partial class AddSpotToMonsterSpawnArea : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Spot",
                schema: "config",
                table: "MonsterSpawnArea",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "SpotNumber",
                schema: "config",
                table: "MonsterSpawnArea",
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Spot",
                schema: "config",
                table: "MonsterSpawnArea");

            migrationBuilder.DropColumn(
                name: "SpotNumber",
                schema: "config",
                table: "MonsterSpawnArea");
        }
    }
}
