using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolTransport.Migrations
{
    /// <inheritdoc />
    public partial class RestructureZoneRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Routes_Zones_ZoneId",
                table: "Routes");

            migrationBuilder.DropForeignKey(
                name: "FK_Stops_Zones_ZoneId",
                table: "Stops");

            migrationBuilder.DropIndex(
                name: "IX_Stops_ZoneId",
                table: "Stops");

            migrationBuilder.DropIndex(
                name: "IX_Routes_ZoneId",
                table: "Routes");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "Stops");

            migrationBuilder.DropColumn(
                name: "ZoneId",
                table: "Routes");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "Stops",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ZoneId",
                table: "Routes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Stops_ZoneId",
                table: "Stops",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_ZoneId",
                table: "Routes",
                column: "ZoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_Routes_Zones_ZoneId",
                table: "Routes",
                column: "ZoneId",
                principalTable: "Zones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Stops_Zones_ZoneId",
                table: "Stops",
                column: "ZoneId",
                principalTable: "Zones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
