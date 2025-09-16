using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class RenameCoreParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_CORE_CFG_Parameters",
                table: "CORE_CFG_Parameters");

            migrationBuilder.RenameTable(
                name: "CORE_CFG_Parameters",
                newName: "Core_Parameters");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Core_Parameters",
                table: "Core_Parameters",
                column: "ParameterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Core_Parameters",
                table: "Core_Parameters");

            migrationBuilder.RenameTable(
                name: "Core_Parameters",
                newName: "CORE_CFG_Parameters");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CORE_CFG_Parameters",
                table: "CORE_CFG_Parameters",
                column: "ParameterId");
        }
    }
}
