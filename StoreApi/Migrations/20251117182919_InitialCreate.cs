using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StoreApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NamaToko = table.Column<string>(type: "TEXT", nullable: false),
                    AlamatToko = table.Column<string>(type: "TEXT", nullable: false),
                    Keterangan = table.Column<string>(type: "TEXT", nullable: true),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Stores",
                columns: new[] { "Id", "AlamatToko", "CreateDate", "Keterangan", "Latitude", "Longitude", "NamaToko" },
                values: new object[,]
                {
                    { 1, "Jalan Merdeka No. 1", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toko pertama", -6.2000000000000002, 106.816666, "Toko Satu" },
                    { 2, "Jalan Sudirman No. 10", new DateTime(2023, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Toko kedua", -6.21, 106.81699999999999, "Toko Dua" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stores");
        }
    }
}
