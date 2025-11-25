using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Far7tnaBackend.Api.Migrations
{
    /// <inheritdoc />
    public partial class Fix_Model_Relations_OwnerUserId : Migration
    {
        /// <inheritdoc />
        //protected override void Up(MigrationBuilder migrationBuilder)
        //{
        //    migrationBuilder.DropForeignKey(
        //        name: "FK_Bookings_Services_ServiceId",
        //        table: "Bookings");

        //    migrationBuilder.DropForeignKey(
        //        name: "FK_Bookings_Vendors_VendorId",
        //        table: "Bookings");

        //    migrationBuilder.DropIndex(
        //        name: "IX_Services_VendorId",
        //        table: "Services");

        //    migrationBuilder.DropIndex(
        //        name: "IX_Products_VendorId",
        //        table: "Products");

        //    migrationBuilder.DropIndex(
        //        name: "IX_Notifications_UserId",
        //        table: "Notifications");

        //    migrationBuilder.DropIndex(
        //        name: "IX_Bookings_VendorId",
        //        table: "Bookings");

        //    migrationBuilder.AlterColumn<string>(
        //        name: "Name",
        //        table: "Vendors",
        //        type: "nvarchar(200)",
        //        maxLength: 200,
        //        nullable: false,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)");

        //    migrationBuilder.AlterColumn<string>(
        //        name: "ContactPhone",
        //        table: "Vendors",
        //        type: "nvarchar(50)",
        //        maxLength: 50,
        //        nullable: true,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)",
        //        oldNullable: true);

        //    migrationBuilder.AlterColumn<string>(
        //        name: "Address",
        //        table: "Vendors",
        //        type: "nvarchar(300)",
        //        maxLength: 300,
        //        nullable: true,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)",
        //        oldNullable: true);

        //    migrationBuilder.AddColumn<Guid>(
        //        name: "OwnerUserId",
        //        table: "Vendors",
        //        type: "uniqueidentifier",
        //        nullable: false,
        //        defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        //    migrationBuilder.AddColumn<bool>(
        //        name: "IsLocked",
        //        table: "Users",
        //        type: "bit",
        //        nullable: false,
        //        defaultValue: false);

        //    migrationBuilder.AlterColumn<string>(
        //        name: "Title",
        //        table: "Services",
        //        type: "nvarchar(200)",
        //        maxLength: 200,
        //        nullable: false,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)");

        //    migrationBuilder.AlterColumn<string>(
        //        name: "TargetType",
        //        table: "Reviews",
        //        type: "nvarchar(30)",
        //        maxLength: 30,
        //        nullable: false,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)");

        //    migrationBuilder.AlterColumn<string>(
        //        name: "Name",
        //        table: "Products",
        //        type: "nvarchar(200)",
        //        maxLength: 200,
        //        nullable: false,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)");

        //    migrationBuilder.AddColumn<Guid>(
        //        name: "UserId1",
        //        table: "Notifications",
        //        type: "uniqueidentifier",
        //        nullable: false,
        //        defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        //    migrationBuilder.AlterColumn<string>(
        //        name: "Status",
        //        table: "Bookings",
        //        type: "nvarchar(50)",
        //        maxLength: 50,
        //        nullable: false,
        //        oldClrType: typeof(string),
        //        oldType: "nvarchar(max)");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Vendors_OwnerUserId",
        //        table: "Vendors",
        //        column: "OwnerUserId");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Services_VendorId_Title",
        //        table: "Services",
        //        columns: new[] { "VendorId", "Title" });

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Reviews_TargetType_TargetId",
        //        table: "Reviews",
        //        columns: new[] { "TargetType", "TargetId" });

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Products_VendorId_Name",
        //        table: "Products",
        //        columns: new[] { "VendorId", "Name" });

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Notifications_UserId_IsRead",
        //        table: "Notifications",
        //        columns: new[] { "UserId", "IsRead" });

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Notifications_UserId1",
        //        table: "Notifications",
        //        column: "UserId1");

        //    migrationBuilder.CreateIndex(
        //        name: "IX_Bookings_VendorId_DateUtc",
        //        table: "Bookings",
        //        columns: new[] { "VendorId", "DateUtc" });

        //    migrationBuilder.AddForeignKey(
        //        name: "FK_Bookings_Services_ServiceId",
        //        table: "Bookings",
        //        column: "ServiceId",
        //        principalTable: "Services",
        //        principalColumn: "Id",
        //        onDelete: ReferentialAction.Restrict);

        //    migrationBuilder.AddForeignKey(
        //        name: "FK_Bookings_Vendors_VendorId",
        //        table: "Bookings",
        //        column: "VendorId",
        //        principalTable: "Vendors",
        //        principalColumn: "Id",
        //        onDelete: ReferentialAction.Restrict);

        //    migrationBuilder.AddForeignKey(
        //        name: "FK_Notifications_Users_UserId1",
        //        table: "Notifications",
        //        column: "UserId1",
        //        principalTable: "Users",
        //        principalColumn: "Id",
        //        onDelete: ReferentialAction.Cascade);

        //    migrationBuilder.AddForeignKey(
        //        name: "FK_Vendors_Users_OwnerUserId",
        //        table: "Vendors",
        //        column: "OwnerUserId",
        //        principalTable: "Users",
        //        principalColumn: "Id",
        //        onDelete: ReferentialAction.Restrict);
        //}
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /// ---- SAFELY DROP EXISTING FKs (if they exist) ----
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Services_ServiceId')
    ALTER TABLE [Bookings] DROP CONSTRAINT [FK_Bookings_Services_ServiceId];

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Vendors_VendorId')
    ALTER TABLE [Bookings] DROP CONSTRAINT [FK_Bookings_Vendors_VendorId];

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Vendors_Users_OwnerUserId')
    ALTER TABLE [Vendors] DROP CONSTRAINT [FK_Vendors_Users_OwnerUserId];

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId1')
    ALTER TABLE [Notifications] DROP CONSTRAINT [FK_Notifications_Users_UserId1];

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId')
    ALTER TABLE [Notifications] DROP CONSTRAINT [FK_Notifications_Users_UserId];
");

            // ---- (اختياري) لو كان اتولد عمود UserId1 احذفه:
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UserId1' AND Object_ID = Object_ID('dbo.Notifications'))
    ALTER TABLE [Notifications] DROP COLUMN [UserId1];
");

            // ---- RE-ADD FKs WITH THE WANTED BEHAVIOR ----
            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Services_ServiceId",
                table: "Bookings",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Vendors_VendorId",
                table: "Bookings",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendors_Users_OwnerUserId",
                table: "Vendors",
                column: "OwnerUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Notifications -> Users (NO ACTION لتجنب multiple cascade paths)
            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }


        /// <inheritdoc />
        //    protected override void Down(MigrationBuilder migrationBuilder)
        //    {
        //        migrationBuilder.DropForeignKey(
        //            name: "FK_Bookings_Services_ServiceId",
        //            table: "Bookings");

        //        migrationBuilder.DropForeignKey(
        //            name: "FK_Bookings_Vendors_VendorId",
        //            table: "Bookings");

        //        migrationBuilder.DropForeignKey(
        //            name: "FK_Notifications_Users_UserId1",
        //            table: "Notifications");

        //        migrationBuilder.DropForeignKey(
        //            name: "FK_Vendors_Users_OwnerUserId",
        //            table: "Vendors");

        //        migrationBuilder.DropIndex(
        //            name: "IX_Vendors_OwnerUserId",
        //            table: "Vendors");

        //        migrationBuilder.DropIndex(
        //            name: "IX_Services_VendorId_Title",
        //            table: "Services");

        //        migrationBuilder.DropIndex(
        //            name: "IX_Reviews_TargetType_TargetId",
        //            table: "Reviews");

        //        migrationBuilder.DropIndex(
        //            name: "IX_Products_VendorId_Name",
        //            table: "Products");

        //        migrationBuilder.DropForeignKey(
        //name: "FK_Notifications_Users_UserId",
        //table: "Notifications");

        //        migrationBuilder.AddForeignKey(
        //            name: "FK_Notifications_Users_UserId",
        //            table: "Notifications",

        //            column: "UserId",
        //            principalTable: "Users",
        //            principalColumn: "Id",
        //            onDelete: ReferentialAction.NoAction);

        //        migrationBuilder.DropIndex(
        //            name: "IX_Bookings_VendorId_DateUtc",
        //            table: "Bookings");

        //        migrationBuilder.DropColumn(
        //            name: "OwnerUserId",
        //            table: "Vendors");

        //        migrationBuilder.DropColumn(
        //            name: "IsLocked",
        //            table: "Users");

        //        migrationBuilder.DropColumn(
        //            name: "UserId1",
        //            table: "Notifications");

        //        migrationBuilder.AlterColumn<string>(
        //            name: "Name",
        //            table: "Vendors",
        //            type: "nvarchar(max)",
        //            nullable: false,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(200)",
        //            oldMaxLength: 200);

        //        migrationBuilder.AlterColumn<string>(
        //            name: "ContactPhone",
        //            table: "Vendors",
        //            type: "nvarchar(max)",
        //            nullable: true,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(50)",
        //            oldMaxLength: 50,
        //            oldNullable: true);

        //        migrationBuilder.AlterColumn<string>(
        //            name: "Address",
        //            table: "Vendors",
        //            type: "nvarchar(max)",
        //            nullable: true,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(300)",
        //            oldMaxLength: 300,
        //            oldNullable: true);

        //        migrationBuilder.AlterColumn<string>(
        //            name: "Title",
        //            table: "Services",
        //            type: "nvarchar(max)",
        //            nullable: false,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(200)",
        //            oldMaxLength: 200);

        //        migrationBuilder.AlterColumn<string>(
        //            name: "TargetType",
        //            table: "Reviews",
        //            type: "nvarchar(max)",
        //            nullable: false,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(30)",
        //            oldMaxLength: 30);

        //        migrationBuilder.AlterColumn<string>(
        //            name: "Name",
        //            table: "Products",
        //            type: "nvarchar(max)",
        //            nullable: false,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(200)",
        //            oldMaxLength: 200);

        //        migrationBuilder.AlterColumn<string>(
        //            name: "Status",
        //            table: "Bookings",
        //            type: "nvarchar(max)",
        //            nullable: false,
        //            oldClrType: typeof(string),
        //            oldType: "nvarchar(50)",
        //            oldMaxLength: 50);

        //        migrationBuilder.CreateIndex(
        //            name: "IX_Services_VendorId",
        //            table: "Services",
        //            column: "VendorId");

        //        migrationBuilder.CreateIndex(
        //            name: "IX_Products_VendorId",
        //            table: "Products",
        //            column: "VendorId");

        //        migrationBuilder.CreateIndex(
        //            name: "IX_Notifications_UserId",
        //            table: "Notifications",
        //            column: "UserId");

        //        migrationBuilder.CreateIndex(
        //            name: "IX_Bookings_VendorId",
        //            table: "Bookings",
        //            column: "VendorId");

        //        migrationBuilder.AddForeignKey(
        //            name: "FK_Bookings_Services_ServiceId",
        //            table: "Bookings",
        //            column: "ServiceId",
        //            principalTable: "Services",
        //            principalColumn: "Id",
        //            onDelete: ReferentialAction.Cascade);

        //        migrationBuilder.AddForeignKey(
        //            name: "FK_Bookings_Vendors_VendorId",
        //            table: "Bookings",
        //            column: "VendorId",
        //            principalTable: "Vendors",
        //            principalColumn: "Id",
        //            onDelete: ReferentialAction.Cascade);
        //    }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // احذف FK من Notifications (UserId)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Services_ServiceId')
    ALTER TABLE [Bookings] DROP CONSTRAINT [FK_Bookings_Services_ServiceId];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Vendors_VendorId')
    ALTER TABLE [Bookings] DROP CONSTRAINT [FK_Bookings_Vendors_VendorId];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Vendors_Users_OwnerUserId')
    ALTER TABLE [Vendors] DROP CONSTRAINT [FK_Vendors_Users_OwnerUserId];
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId')
    ALTER TABLE [Notifications] DROP CONSTRAINT [FK_Notifications_Users_UserId];
");

            // رجّع الفهرس لو لزم (اختياري بالـ Down)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notifications_UserId_IsRead')
BEGIN
    DROP INDEX [IX_Notifications_UserId_IsRead] ON [Notifications];
END
");

            // ⚠️ لا ترجع UserId1 نهائيًا
            // لا تعيد Cascade على Bookings لتجنّب multiple cascade paths
            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Services_ServiceId",
                table: "Bookings",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Vendors_VendorId",
                table: "Bookings",
                column: "VendorId",
                principalTable: "Vendors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vendors_Users_OwnerUserId",
                table: "Vendors",
                column: "OwnerUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

    }
}
