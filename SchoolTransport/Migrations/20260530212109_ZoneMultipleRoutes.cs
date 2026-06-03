using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolTransport.Migrations
{
    /// <inheritdoc />
    public partial class ZoneMultipleRoutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Zones_Routes_RouteId",
                table: "Zones");

            migrationBuilder.DropIndex(
                name: "IX_Zones_RouteId",
                table: "Zones");

            migrationBuilder.DropColumn(
                name: "RouteId",
                table: "Zones");

            migrationBuilder.CreateTable(
                name: "ZoneRoutes",
                columns: table => new
                {
                    ZoneId = table.Column<int>(type: "int", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZoneRoutes", x => new { x.ZoneId, x.RouteId });
                    table.ForeignKey(
                        name: "FK_ZoneRoutes_Routes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "Routes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ZoneRoutes_Zones_ZoneId",
                        column: x => x.ZoneId,
                        principalTable: "Zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ZoneRoutes_RouteId",
                table: "ZoneRoutes",
                column: "RouteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ZoneRoutes");

            migrationBuilder.AddColumn<int>(
                name: "RouteId",
                table: "Zones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Zones_RouteId",
                table: "Zones",
                column: "RouteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Zones_Routes_RouteId",
                table: "Zones",
                column: "RouteId",
                principalTable: "Routes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
