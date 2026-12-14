using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonelTakipSistemi_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addYoneticiEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Yoneticiler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    YoneticiAd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    YoneticiSoyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    YoneticiEposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    YoneticiSifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OlusturulmaTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yoneticiler", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Yoneticiler");
        }
    }
}
