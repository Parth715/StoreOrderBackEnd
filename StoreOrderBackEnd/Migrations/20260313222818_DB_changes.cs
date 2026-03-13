using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoreOrderBackEnd.Migrations
{
    public partial class DB_changes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductsOrdered_Receipts_ReceiptId",
                table: "ProductsOrdered");

            migrationBuilder.DropIndex(
                name: "IX_ProductsOrdered_ReceiptId",
                table: "ProductsOrdered");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "ProductsOrdered");

            migrationBuilder.DropColumn(
                name: "ReceiptId",
                table: "ProductsOrdered");

            migrationBuilder.RenameColumn(
                name: "VendorType",
                table: "ProductsOrdered",
                newName: "ProductId");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "ProductsOrdered",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReceiptsId",
                table: "ProductsOrdered",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductsOrdered_ProductId",
                table: "ProductsOrdered",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductsOrdered_ReceiptsId",
                table: "ProductsOrdered",
                column: "ReceiptsId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductsOrdered_Products_ProductId",
                table: "ProductsOrdered",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductsOrdered_Receipts_ReceiptsId",
                table: "ProductsOrdered",
                column: "ReceiptsId",
                principalTable: "Receipts",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductsOrdered_Products_ProductId",
                table: "ProductsOrdered");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductsOrdered_Receipts_ReceiptsId",
                table: "ProductsOrdered");

            migrationBuilder.DropIndex(
                name: "IX_ProductsOrdered_ProductId",
                table: "ProductsOrdered");

            migrationBuilder.DropIndex(
                name: "IX_ProductsOrdered_ReceiptsId",
                table: "ProductsOrdered");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "ProductsOrdered");

            migrationBuilder.DropColumn(
                name: "ReceiptsId",
                table: "ProductsOrdered");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "ProductsOrdered",
                newName: "VendorType");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ProductsOrdered",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReceiptId",
                table: "ProductsOrdered",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductsOrdered_ReceiptId",
                table: "ProductsOrdered",
                column: "ReceiptId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductsOrdered_Receipts_ReceiptId",
                table: "ProductsOrdered",
                column: "ReceiptId",
                principalTable: "Receipts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
