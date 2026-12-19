using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatCouldPossiblyGoWrong.NotificationService.HostSide.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261212154655_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "NotificationDeliveries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Channel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                AttemptCount = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DestinationAddress = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                ExternalMessageId = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                FailedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastAttemptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastErrorMessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                NotificationId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NotificationDeliveries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Data = table.Column<string>(type: "jsonb", nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Content = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DismissedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Link = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                ReadAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                RecipientUserId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                TemplateKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_NotificationDeliveries_NotificationId",
            table: "NotificationDeliveries",
            column: "NotificationId");

        migrationBuilder.CreateIndex(
            name: "IX_NotificationDeliveries_Pending",
            table: "NotificationDeliveries",
            column: "CreatedAt",
            filter: "\"Status\" = 'Pending'");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_RecipientUserId_CreatedAt_Unread",
            table: "Notifications",
            columns: new[] { "RecipientUserId", "CreatedAt" },
            descending: new[] { false, true },
            filter: "\"ReadAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "UX_Notifications_RecipientUserId_SourceId",
            table: "Notifications",
            columns: new[] { "RecipientUserId", "SourceId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "NotificationDeliveries");

        migrationBuilder.DropTable(
            name: "Notifications");
    }
}
