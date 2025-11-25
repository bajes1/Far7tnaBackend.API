//using System;
//using Microsoft.EntityFrameworkCore.Migrations;

//#nullable disable

//namespace Far7tnaBackend.Api.Migrations
//{
//    /// <inheritdoc />
//    public partial class Fix_Notifications_And_Precision : Migration
//    {
//        /// <inheritdoc />
//        protected override void Up(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropForeignKey(
//                name: "FK_Notifications_Users_UserId1",
//                table: "Notifications");

//            migrationBuilder.DropIndex(
//                name: "IX_Notifications_UserId1",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "UserId1",
//                table: "Notifications");

//            migrationBuilder.AddColumn<double>(
//                name: "AverageRating",
//                table: "Vendors",
//                type: "float",
//                nullable: false,
//                defaultValue: 0.0);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Vendors",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsActive",
//                table: "Vendors",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<string>(
//                name: "LogoUrl",
//                table: "Vendors",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Vendors",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Users",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<DateTime>(
//                name: "LastLoginAt",
//                table: "Users",
//                type: "datetime2",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "ProfileImageUrl",
//                table: "Users",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Users",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "Category",
//                table: "Services",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Services",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<int>(
//                name: "DurationInHours",
//                table: "Services",
//                type: "int",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "ImageUrl",
//                table: "Services",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Services",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Reviews",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsVisible",
//                table: "Reviews",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Reviews",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "VendorId",
//                table: "Reviews",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "Category",
//                table: "Products",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Products",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "ImageUrl",
//                table: "Products",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsAvailable",
//                table: "Products",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Products",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Notifications",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsDeleted",
//                table: "Notifications",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<Guid>(
//                name: "ReferenceId",
//                table: "Notifications",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<string>(
//                name: "Type",
//                table: "Notifications",
//                type: "nvarchar(max)",
//                nullable: true);

//            migrationBuilder.AddColumn<DateTime>(
//                name: "UpdatedAt",
//                table: "Notifications",
//                type: "datetime2",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Notifications",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "CreatedBy",
//                table: "Bookings",
//                type: "uniqueidentifier",
//                nullable: true);

//            migrationBuilder.AddColumn<decimal>(
//                name: "DepositAmount",
//                table: "Bookings",
//                type: "decimal(18,2)",
//                precision: 18,
//                scale: 2,
//                nullable: true);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsPaid",
//                table: "Bookings",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<bool>(
//                name: "IsRefundableDeposit",
//                table: "Bookings",
//                type: "bit",
//                nullable: false,
//                defaultValue: false);

//            migrationBuilder.AddColumn<decimal>(
//                name: "TotalAmount",
//                table: "Bookings",
//                type: "decimal(18,2)",
//                precision: 18,
//                scale: 2,
//                nullable: true);

//            migrationBuilder.AddColumn<Guid>(
//                name: "UpdatedBy",
//                table: "Bookings",
//                type: "uniqueidentifier",
//                nullable: true);
//        }

//        /// <inheritdoc />
//        protected override void Down(MigrationBuilder migrationBuilder)
//        {
//            migrationBuilder.DropColumn(
//                name: "AverageRating",
//                table: "Vendors");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Vendors");

//            migrationBuilder.DropColumn(
//                name: "IsActive",
//                table: "Vendors");

//            migrationBuilder.DropColumn(
//                name: "LogoUrl",
//                table: "Vendors");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Vendors");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Users");

//            migrationBuilder.DropColumn(
//                name: "LastLoginAt",
//                table: "Users");

//            migrationBuilder.DropColumn(
//                name: "ProfileImageUrl",
//                table: "Users");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Users");

//            migrationBuilder.DropColumn(
//                name: "Category",
//                table: "Services");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Services");

//            migrationBuilder.DropColumn(
//                name: "DurationInHours",
//                table: "Services");

//            migrationBuilder.DropColumn(
//                name: "ImageUrl",
//                table: "Services");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Services");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Reviews");

//            migrationBuilder.DropColumn(
//                name: "IsVisible",
//                table: "Reviews");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Reviews");

//            migrationBuilder.DropColumn(
//                name: "VendorId",
//                table: "Reviews");

//            migrationBuilder.DropColumn(
//                name: "Category",
//                table: "Products");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Products");

//            migrationBuilder.DropColumn(
//                name: "ImageUrl",
//                table: "Products");

//            migrationBuilder.DropColumn(
//                name: "IsAvailable",
//                table: "Products");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Products");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "IsDeleted",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "ReferenceId",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "Type",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "UpdatedAt",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Notifications");

//            migrationBuilder.DropColumn(
//                name: "CreatedBy",
//                table: "Bookings");

//            migrationBuilder.DropColumn(
//                name: "DepositAmount",
//                table: "Bookings");

//            migrationBuilder.DropColumn(
//                name: "IsPaid",
//                table: "Bookings");

//            migrationBuilder.DropColumn(
//                name: "IsRefundableDeposit",
//                table: "Bookings");

//            migrationBuilder.DropColumn(
//                name: "TotalAmount",
//                table: "Bookings");

//            migrationBuilder.DropColumn(
//                name: "UpdatedBy",
//                table: "Bookings");

//            migrationBuilder.AddColumn<Guid>(
//                name: "UserId1",
//                table: "Notifications",
//                type: "uniqueidentifier",
//                nullable: false,
//                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

//            migrationBuilder.CreateIndex(
//                name: "IX_Notifications_UserId1",
//                table: "Notifications",
//                column: "UserId1");

//            migrationBuilder.AddForeignKey(
//                name: "FK_Notifications_Users_UserId1",
//                table: "Notifications",
//                column: "UserId1",
//                principalTable: "Users",
//                principalColumn: "Id",
//                onDelete: ReferentialAction.Cascade);
//        }
//    }
//}



//protected override void Up(MigrationBuilder migrationBuilder)
//{
//    // 1) نظّف أي بقايا UserId1 إن وُجدت (قديمة)
//    migrationBuilder.Sql(@"
//IF COL_LENGTH('dbo.Notifications','UserId1') IS NOT NULL
//BEGIN
//    DECLARE @fk NVARCHAR(128);
//    SELECT TOP 1 @fk = fk.name
//    FROM sys.foreign_keys fk
//    WHERE fk.parent_object_id = OBJECT_ID('dbo.Notifications')
//      AND fk.name LIKE '%UserId1%';

//    IF @fk IS NOT NULL
//        EXEC('ALTER TABLE dbo.Notifications DROP CONSTRAINT ' + QUOTENAME(@fk));

//    ALTER TABLE dbo.Notifications DROP COLUMN UserId1;
//END
//");

//    // 2) توحيد FK Notifications -> Users على UserId وبدون Cascade
//    migrationBuilder.Sql(@"
//IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId')
//    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_Users_UserId;

//ALTER TABLE dbo.Notifications WITH CHECK
//ADD CONSTRAINT FK_Notifications_Users_UserId
//FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
//ON DELETE NO ACTION ON UPDATE NO ACTION;
//");

//    // 3) فهرس عملي لقراءه الاشعارات
//    migrationBuilder.Sql(@"
//IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Notifications_UserId_IsRead' AND object_id=OBJECT_ID('dbo.Notifications'))
//    CREATE INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications(UserId, IsRead);
//");

//    // 4) ضبط الدقة العشرية (لو كانت Max/بدون Precision)
//    migrationBuilder.AlterColumn<decimal>(
//        name: "Price",
//        table: "Products",
//        type: "decimal(18,2)",
//        nullable: false);

//    migrationBuilder.AlterColumn<decimal>(
//        name: "Price",
//        table: "Services",
//        type: "decimal(18,2)",
//        nullable: false);

//    migrationBuilder.AlterColumn<decimal>(
//        name: "DepositAmount",
//        table: "Bookings",
//        type: "decimal(18,2)",
//        nullable: true);

//    migrationBuilder.AlterColumn<decimal>(
//        name: "TotalAmount",
//        table: "Bookings",
//        type: "decimal(18,2)",
//        nullable: true);
//}

//protected override void Down(MigrationBuilder migrationBuilder)
//{
//    // رجوع آمن (نلغي الفهرس والـFK فقط – ما نرجع UserId1)
//    migrationBuilder.Sql(@"
//IF EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Notifications_UserId_IsRead' AND object_id=OBJECT_ID('dbo.Notifications'))
//    DROP INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications;

//IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name='FK_Notifications_Users_UserId')
//    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_Users_UserId;
//");

//    // إرجاع الأعمدة لدقتها السابقة (إن احتجت – ممكن تخليها كما هي)
//    migrationBuilder.AlterColumn<decimal>(
//        name: "Price",
//        table: "Products",
//        type: "decimal(18,2)",
//        nullable: false);

//    migrationBuilder.AlterColumn<decimal>(
//        name: "Price",
//        table: "Services",
//        type: "decimal(18,2)",
//        nullable: false);

//    migrationBuilder.AlterColumn<decimal>(
//        name: "DepositAmount",
//        table: "Bookings",
//        type: "decimal(18,2)",
//        nullable: true);

//    migrationBuilder.AlterColumn<decimal>(
//        name: "TotalAmount",
//        table: "Bookings",
//        type: "decimal(18,2)",
//        nullable: true);
//}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Far7tnaBackend.Api.Migrations
{
    public partial class Fix_Notifications_And_Precision : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) إزالة أي بقايا لعمود UserId1 والـ FK الخاص به إن وجدوا
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Notifications','UserId1') IS NOT NULL
BEGIN
    DECLARE @fk NVARCHAR(128);
    SELECT TOP 1 @fk = fk.name
    FROM sys.foreign_keys fk
    WHERE fk.parent_object_id = OBJECT_ID('dbo.Notifications')
      AND fk.name LIKE '%UserId1%';
    IF @fk IS NOT NULL
        EXEC('ALTER TABLE dbo.Notifications DROP CONSTRAINT ' + QUOTENAME(@fk));
    ALTER TABLE dbo.Notifications DROP COLUMN UserId1;
END");

            // 2) توحيد الربط على UserId فقط (بدون Cascade)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId')
    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_Users_UserId;

ALTER TABLE dbo.Notifications WITH CHECK
ADD CONSTRAINT FK_Notifications_Users_UserId
FOREIGN KEY (UserId) REFERENCES dbo.Users(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;");

            // 3) فهرس مفيد لقراءة الإشعارات
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.indexes 
               WHERE name='IX_Notifications_UserId_IsRead' 
                 AND object_id=OBJECT_ID('dbo.Notifications'))
    CREATE INDEX IX_Notifications_UserId_IsRead 
        ON dbo.Notifications(UserId, IsRead);");

            // 4) فرض الدقة العشرية للأعمدة المالية
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Products','Price') IS NOT NULL
    ALTER TABLE dbo.Products ALTER COLUMN Price decimal(18,2) NOT NULL;

IF COL_LENGTH('dbo.Services','Price') IS NOT NULL
    ALTER TABLE dbo.Services ALTER COLUMN Price decimal(18,2) NOT NULL;

IF COL_LENGTH('dbo.Bookings','DepositAmount') IS NOT NULL
    ALTER TABLE dbo.Bookings ALTER COLUMN DepositAmount decimal(18,2) NULL;

IF COL_LENGTH('dbo.Bookings','TotalAmount') IS NOT NULL
    ALTER TABLE dbo.Bookings ALTER COLUMN TotalAmount decimal(18,2) NULL;
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // إلغاء الفهرس و الـ FK فقط (لا نُعيد UserId1)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes 
           WHERE name='IX_Notifications_UserId_IsRead' 
             AND object_id=OBJECT_ID('dbo.Notifications'))
    DROP INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications;");

            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys 
           WHERE name='FK_Notifications_Users_UserId')
    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_Users_UserId;");
        }
    }
}
