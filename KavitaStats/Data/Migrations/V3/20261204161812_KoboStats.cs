using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KavitaStats.Data.Migrations.V3
{
    /// <inheritdoc />
    public partial class KoboStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "KoboCreateOnDeckCollection",
                table: "UserStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "KoboForwardToStore",
                table: "UserStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "KepubifyEnabled",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KepubifyOffReason",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KepubifySource",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "KoboDefaultsChanged",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KoboDeviceCount",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "KoboImageProcessingDisabled",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KoboSyncInstalls",
                table: "HistoricalSnapshot",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ClientDeviceTypeStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClientType = table.Column<int>(type: "INTEGER", nullable: false),
                    ActiveCount = table.Column<int>(type: "INTEGER", nullable: false),
                    ServerStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientDeviceTypeStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientDeviceTypeStat_ServerStat_ServerStatId",
                        column: x => x.ServerStatId,
                        principalTable: "ServerStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KoboDeviceStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Model = table.Column<string>(type: "TEXT", nullable: true),
                    Preset = table.Column<int>(type: "INTEGER", nullable: false),
                    IsGreyscale = table.Column<bool>(type: "INTEGER", nullable: false),
                    Quality = table.Column<int>(type: "INTEGER", nullable: false),
                    AutoContrast = table.Column<bool>(type: "INTEGER", nullable: false),
                    BlackLevel = table.Column<bool>(type: "INTEGER", nullable: false),
                    CropMargins = table.Column<int>(type: "INTEGER", nullable: false),
                    Spreads = table.Column<int>(type: "INTEGER", nullable: false),
                    GammaSet = table.Column<bool>(type: "INTEGER", nullable: false),
                    Upscale = table.Column<bool>(type: "INTEGER", nullable: false),
                    ReadingDirectionOverride = table.Column<int>(type: "INTEGER", nullable: true),
                    UserStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KoboDeviceStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KoboDeviceStat_UserStat_UserStatId",
                        column: x => x.UserStatId,
                        principalTable: "UserStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientDeviceTypeStat_ServerStatId",
                table: "ClientDeviceTypeStat",
                column: "ServerStatId");

            migrationBuilder.CreateIndex(
                name: "IX_KoboDeviceStat_UserStatId",
                table: "KoboDeviceStat",
                column: "UserStatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientDeviceTypeStat");

            migrationBuilder.DropTable(
                name: "KoboDeviceStat");

            migrationBuilder.DropColumn(
                name: "KoboCreateOnDeckCollection",
                table: "UserStat");

            migrationBuilder.DropColumn(
                name: "KoboForwardToStore",
                table: "UserStat");

            migrationBuilder.DropColumn(
                name: "KepubifyEnabled",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "KepubifyOffReason",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "KepubifySource",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "KoboDefaultsChanged",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "KoboDeviceCount",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "KoboImageProcessingDisabled",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "KoboSyncInstalls",
                table: "HistoricalSnapshot");
        }
    }
}
