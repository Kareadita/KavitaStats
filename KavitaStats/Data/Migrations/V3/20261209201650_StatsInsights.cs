using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KavitaStats.Data.Migrations.V3
{
    /// <inheritdoc />
    public partial class StatsInsights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CpuArchitecture",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScrobbleBacklogCount",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScrobbleBacklogOldestDays",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "X64InstructionLevel",
                table: "ServerStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ComicSeriesIssuesOnly",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ComicSeriesVolumesAndIssues",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ComicSeriesVolumesOnly",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeriesMatchFailed",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeriesMatchOptedOut",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeriesMatched",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeriesNotMatched",
                table: "LibraryStat",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CollectionSourceStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Source = table.Column<int>(type: "INTEGER", nullable: false),
                    Count = table.Column<int>(type: "INTEGER", nullable: false),
                    MissingSeriesCount = table.Column<int>(type: "INTEGER", nullable: false),
                    UserStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionSourceStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CollectionSourceStat_UserStat_UserStatId",
                        column: x => x.UserStatId,
                        principalTable: "UserStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KavitaPlusFailureStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<int>(type: "INTEGER", nullable: false),
                    Count = table.Column<int>(type: "INTEGER", nullable: false),
                    ServerStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KavitaPlusFailureStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KavitaPlusFailureStat_ServerStat_ServerStatId",
                        column: x => x.ServerStatId,
                        principalTable: "ServerStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MatchProviderStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Provider = table.Column<int>(type: "INTEGER", nullable: false),
                    Count = table.Column<int>(type: "INTEGER", nullable: false),
                    ServerStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchProviderStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchProviderStat_ServerStat_ServerStatId",
                        column: x => x.ServerStatId,
                        principalTable: "ServerStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReadingListProviderStat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Provider = table.Column<int>(type: "INTEGER", nullable: false),
                    Count = table.Column<int>(type: "INTEGER", nullable: false),
                    UserStatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReadingListProviderStat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReadingListProviderStat_UserStat_UserStatId",
                        column: x => x.UserStatId,
                        principalTable: "UserStat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CollectionSourceStat_UserStatId",
                table: "CollectionSourceStat",
                column: "UserStatId");

            migrationBuilder.CreateIndex(
                name: "IX_KavitaPlusFailureStat_ServerStatId",
                table: "KavitaPlusFailureStat",
                column: "ServerStatId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchProviderStat_ServerStatId",
                table: "MatchProviderStat",
                column: "ServerStatId");

            migrationBuilder.CreateIndex(
                name: "IX_ReadingListProviderStat_UserStatId",
                table: "ReadingListProviderStat",
                column: "UserStatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CollectionSourceStat");

            migrationBuilder.DropTable(
                name: "KavitaPlusFailureStat");

            migrationBuilder.DropTable(
                name: "MatchProviderStat");

            migrationBuilder.DropTable(
                name: "ReadingListProviderStat");

            migrationBuilder.DropColumn(
                name: "CpuArchitecture",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "ScrobbleBacklogCount",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "ScrobbleBacklogOldestDays",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "X64InstructionLevel",
                table: "ServerStat");

            migrationBuilder.DropColumn(
                name: "ComicSeriesIssuesOnly",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "ComicSeriesVolumesAndIssues",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "ComicSeriesVolumesOnly",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "SeriesMatchFailed",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "SeriesMatchOptedOut",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "SeriesMatched",
                table: "LibraryStat");

            migrationBuilder.DropColumn(
                name: "SeriesNotMatched",
                table: "LibraryStat");
        }
    }
}
