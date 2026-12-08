using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RoommateApp.Db.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserApartments",
                keyColumns: new[] { "ApartmentId", "UserId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "UserApartments",
                keyColumns: new[] { "ApartmentId", "UserId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "UserApartments",
                keyColumns: new[] { "ApartmentId", "UserId" },
                keyValues: new object[] { 1, 7 });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Name", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "peter@roommate.hu", "Kovács Péter", "PETER@ROOMMATE.HU", "PETER@ROOMMATE.HU", "peter@roommate.hu" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Name", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "anna@roommate.hu", "Tóth Anna", "ANNA@ROOMMATE.HU", "ANNA@ROOMMATE.HU", "anna@roommate.hu" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "Name", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "mate@roommate.hu", "Szabó Máté", "MATE@ROOMMATE.HU", "MATE@ROOMMATE.HU", "mate@roommate.hu" });

            migrationBuilder.UpdateData(
                table: "UserApartments",
                keyColumns: new[] { "ApartmentId", "UserId" },
                keyValues: new object[] { 1, 1 },
                column: "IsAdmin",
                value: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Name", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "szebi@roommate.hu", "Barzaghi Sebastian David", "SZEBI@ROOMMATE.HU", "SZEBI@ROOMMATE.HU", "szebi@roommate.hu" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Name", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "kajti@roommate.hu", "Kajtár Máté", "KAJTI@ROOMMATE.HU", "KAJTI@ROOMMATE.HU", "kajti@roommate.hu" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "Name", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { "pappito@roommate.hu", "Papp Ádám", "PAPPITO@ROOMMATE.HU", "PAPPITO@ROOMMATE.HU", "pappito@roommate.hu" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 5, 0, "SEED-CONCURRENCY-5", "ujvi@roommate.hu", false, false, null, "Bognár Balázs László", "UJVI@ROOMMATE.HU", "UJVI@ROOMMATE.HU", null, null, false, "SEED-STAMP-5", false, "ujvi@roommate.hu" },
                    { 6, 0, "SEED-CONCURRENCY-6", "dina@roommate.hu", false, false, null, "Fábián Edina", "DINA@ROOMMATE.HU", "DINA@ROOMMATE.HU", null, null, false, "SEED-STAMP-6", false, "dina@roommate.hu" },
                    { 7, 0, "SEED-CONCURRENCY-7", "ana@roommate.hu", false, false, null, "Léránt Anna", "ANA@ROOMMATE.HU", "ANA@ROOMMATE.HU", null, null, false, "SEED-STAMP-7", false, "ana@roommate.hu" }
                });

            migrationBuilder.UpdateData(
                table: "UserApartments",
                keyColumns: new[] { "ApartmentId", "UserId" },
                keyValues: new object[] { 1, 1 },
                column: "IsAdmin",
                value: true);

            migrationBuilder.InsertData(
                table: "UserApartments",
                columns: new[] { "ApartmentId", "UserId", "IsAdmin" },
                values: new object[,]
                {
                    { 1, 5, false },
                    { 1, 6, false },
                    { 1, 7, false }
                });
        }
    }
}
