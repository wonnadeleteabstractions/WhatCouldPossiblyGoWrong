using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatCouldPossiblyGoWrong.BlobService.HostSide.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261222233435_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "StoredFiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                ActualSize = table.Column<long>(type: "bigint", nullable: true),
                Bucket = table.Column<string>(type: "character varying(63)", maxLength: 63, nullable: false),
                ContentType = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DeclaredSize = table.Column<long>(type: "bigint", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                ObjectKey = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                OwnerService = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                UploadedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                UploadedBy = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StoredFiles", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_StoredFiles_OwnerService_CreatedAt",
            table: "StoredFiles",
            columns: new[] { "OwnerService", "CreatedAt" },
            descending: new[] { false, true });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "StoredFiles");
    }
}