using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KavitaStats.Data.Migrations.V3
{
    /// <inheritdoc />
    public partial class OnboardingStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalImages",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastScanOutcome",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OnNetworkMount",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ImageOriginStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Origin = table.Column<int>(type: "INTEGER", nullable: false),
                    Count = table.Column<int>(type: "INTEGER", nullable: false),
                    ServerStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImageOriginStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImageOriginStat_ServerStat_ServerStatId",
                        column: x => x.ServerStatId,
                        principalTable: "ServerStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ImageOriginStat_ServerStatId",
                table: "ImageOriginStat",
                column: "ServerStatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImageOriginStat");

            migrationBuilder.DropColumn(
                name: "TotalImages",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "LastScanOutcome",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "OnNetworkMount",
                table: "LibraryStat");
        }
    }
}
