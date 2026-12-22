using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieRental.Migrations.Rental
{
    /// <inheritdoc />
    public partial class SeedRental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "rental",
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "rental",
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { "amal@example.com", 2, "Amal Ben Salah" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { "youssef@example.com", 1, "Youssef Trabelsi" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Standard");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Premium");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Gold");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { null, 1, "Ahmed" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { null, 2, "Mohamed" });

            migrationBuilder.InsertData(
                schema: "rental",
                table: "Customers",
                columns: new[] { "Id", "Email", "MembershipTypeId", "Name" },
                values: new object[] { 3, null, 3, "Ali" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Pay as You Go");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Monthly");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Annual");

            migrationBuilder.InsertData(
                schema: "rental",
                table: "Rentals",
                columns: new[] { "Id", "CustomerId", "MovieId", "RentedAt" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, 2, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }
    }
}
