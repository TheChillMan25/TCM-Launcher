using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TCM_Launcher.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceForgeVersionWithLoaderVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ForgeVersion",
                table: "GameProfiles",
                newName: "LoaderVersion");

            migrationBuilder.AddColumn<int>(
                name: "LoaderType",
                table: "GameProfiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                UPDATE ""GameProfiles""
                SET ""LoaderType"" = 1
                WHERE ""LoaderVersion"" IS NOT NULL AND TRIM(""LoaderVersion"") <> '';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaderType",
                table: "GameProfiles");

            migrationBuilder.RenameColumn(
                name: "LoaderVersion",
                table: "GameProfiles",
                newName: "ForgeVersion");
        }
    }
}
