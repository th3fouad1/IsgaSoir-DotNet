using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace isgasoir.Migrations
{
    /// <inheritdoc />
    public partial class AddActiviteAndChapterFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chapitres_modules_ModuleId",
                table: "chapitres");

            migrationBuilder.AlterColumn<long>(
                name: "ModuleId",
                table: "chapitres",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "chapitres",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Objectifs",
                table: "chapitres",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "activites",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Consignes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChapitreId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_activites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_activites_chapitres_ChapitreId",
                        column: x => x.ChapitreId,
                        principalTable: "chapitres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_activites_ChapitreId",
                table: "activites",
                column: "ChapitreId");

            migrationBuilder.AddForeignKey(
                name: "FK_chapitres_modules_ModuleId",
                table: "chapitres",
                column: "ModuleId",
                principalTable: "modules",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chapitres_modules_ModuleId",
                table: "chapitres");

            migrationBuilder.DropTable(
                name: "activites");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "chapitres");

            migrationBuilder.DropColumn(
                name: "Objectifs",
                table: "chapitres");

            migrationBuilder.AlterColumn<long>(
                name: "ModuleId",
                table: "chapitres",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_chapitres_modules_ModuleId",
                table: "chapitres",
                column: "ModuleId",
                principalTable: "modules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
