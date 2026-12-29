using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RetailPricing.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261221082409_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Product",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Product", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Store",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StoreCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Store", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "StorePrice",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StoreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StorePrice", x => x.Id);
                table.CheckConstraint("CK_StorePrice_PositivePrice", "[Price] > 0");
                table.ForeignKey(
                    name: "FK_StorePrice_Product_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Product",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StorePrice_Store_StoreId",
                    column: x => x.StoreId,
                    principalTable: "Store",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PriceHistory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StorePriceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OldPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                NewPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ChangedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PriceHistory", x => x.Id);
                table.CheckConstraint("CK_PriceHistory_DifferentPrices", "[OldPrice] IS NULL OR [OldPrice] <> [NewPrice]");
                table.CheckConstraint("CK_PriceHistory_PositiveNewPrice", "[NewPrice] > 0");
                table.CheckConstraint("CK_PriceHistory_PositiveOldPrice", "[OldPrice] IS NULL OR [OldPrice] > 0");
                table.ForeignKey(
                    name: "FK_PriceHistory_StorePrice_StorePriceId",
                    column: x => x.StorePriceId,
                    principalTable: "StorePrice",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PriceHistory_StorePriceId",
            table: "PriceHistory",
            column: "StorePriceId");

        migrationBuilder.CreateIndex(
            name: "IX_Product_SKU",
            table: "Product",
            column: "SKU",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Store_StoreCode",
            table: "Store",
            column: "StoreCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StorePrice_ProductId",
            table: "StorePrice",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_StorePrice_StoreId_ProductId",
            table: "StorePrice",
            columns: new[] { "StoreId", "ProductId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "PriceHistory");

        migrationBuilder.DropTable(
            name: "StorePrice");

        migrationBuilder.DropTable(
            name: "Product");

        migrationBuilder.DropTable(
            name: "Store");
    }
}
