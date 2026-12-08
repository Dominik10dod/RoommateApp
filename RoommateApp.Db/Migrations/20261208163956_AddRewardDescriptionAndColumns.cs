using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoommateApp.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddRewardDescriptionAndColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomColumnsJson",
                table: "Apartments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RewardDescription",
                table: "Apartments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Apartments",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CustomColumnsJson", "RewardDescription" },
                values: new object[] { "[]", "Friday Pizza Night! 🍕" });

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 3,
                column: "DueDateText",
                value: "Dec 24");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 4,
                column: "DueDateText",
                value: "Dec 25");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 5,
                column: "DueDateText",
                value: "Dec 26");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 8,
                column: "DueDateText",
                value: "Dec 24");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 9,
                column: "DueDateText",
                value: "Done · Dec 21");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 10,
                column: "DueDateText",
                value: "Done · Dec 22");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 11,
                column: "DueDateText",
                value: "Done · Dec 22");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 12,
                column: "DueDateText",
                value: "Done · Dec 23");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomColumnsJson",
                table: "Apartments");

            migrationBuilder.DropColumn(
                name: "RewardDescription",
                table: "Apartments");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 3,
                column: "DueDateText",
                value: "Oct 24");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 4,
                column: "DueDateText",
                value: "Oct 25");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 5,
                column: "DueDateText",
                value: "Oct 26");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 8,
                column: "DueDateText",
                value: "Oct 24");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 9,
                column: "DueDateText",
                value: "Done · Oct 21");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 10,
                column: "DueDateText",
                value: "Done · Oct 22");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 11,
                column: "DueDateText",
                value: "Done · Oct 22");

            migrationBuilder.UpdateData(
                table: "Chores",
                keyColumn: "Id",
                keyValue: 12,
                column: "DueDateText",
                value: "Done · Oct 23");
        }
    }
}
