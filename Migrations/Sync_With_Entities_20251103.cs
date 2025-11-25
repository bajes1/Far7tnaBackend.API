using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Far7tnaBackend.Api.Migrations
{
    public partial class Sync_With_Entities_20251103 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ===== USERS =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'ProfileImageUrl' AND object_id = OBJECT_ID('dbo.Users'))
    ALTER TABLE dbo.Users ADD ProfileImageUrl NVARCHAR(500) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'LastLoginAt' AND object_id = OBJECT_ID('dbo.Users'))
    ALTER TABLE dbo.Users ADD LastLoginAt DATETIME2 NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IsLocked' AND object_id = OBJECT_ID('dbo.Users'))
    ALTER TABLE dbo.Users ADD IsLocked BIT NOT NULL CONSTRAINT DF_Users_IsLocked DEFAULT(0);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND object_id = OBJECT_ID('dbo.Users'))
    ALTER TABLE dbo.Users ADD CreatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND object_id = OBJECT_ID('dbo.Users'))
    ALTER TABLE dbo.Users ADD UpdatedBy UNIQUEIDENTIFIER NULL;
");

            // ===== VENDORS =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IsActive' AND object_id = OBJECT_ID('dbo.Vendors'))
    ALTER TABLE dbo.Vendors ADD IsActive BIT NOT NULL CONSTRAINT DF_Vendors_IsActive DEFAULT(1);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'LogoUrl' AND object_id = OBJECT_ID('dbo.Vendors'))
    ALTER TABLE dbo.Vendors ADD LogoUrl NVARCHAR(500) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'AverageRating' AND object_id = OBJECT_ID('dbo.Vendors'))
    ALTER TABLE dbo.Vendors ADD AverageRating FLOAT NOT NULL CONSTRAINT DF_Vendors_AverageRating DEFAULT(0);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND object_id = OBJECT_ID('dbo.Vendors'))
    ALTER TABLE dbo.Vendors ADD CreatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND object_id = OBJECT_ID('dbo.Vendors'))
    ALTER TABLE dbo.Vendors ADD UpdatedBy UNIQUEIDENTIFIER NULL;

-- OwnerUserId موجود عندك بالفعل، فقط نتأكد من الفهرس والـ FK
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vendors_OwnerUserId' AND object_id = OBJECT_ID('dbo.Vendors'))
    CREATE INDEX IX_Vendors_OwnerUserId ON dbo.Vendors(OwnerUserId);

IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Vendors_Users_OwnerUserId')
    ALTER TABLE dbo.Vendors DROP CONSTRAINT FK_Vendors_Users_OwnerUserId;

ALTER TABLE dbo.Vendors WITH CHECK
ADD CONSTRAINT FK_Vendors_Users_OwnerUserId
FOREIGN KEY (OwnerUserId) REFERENCES dbo.Users(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;
");

            // ===== SERVICES =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'ImageUrl' AND object_id = OBJECT_ID('dbo.Services'))
    ALTER TABLE dbo.Services ADD ImageUrl NVARCHAR(500) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'Category' AND object_id = OBJECT_ID('dbo.Services'))
    ALTER TABLE dbo.Services ADD Category NVARCHAR(100) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'DurationInHours' AND object_id = OBJECT_ID('dbo.Services'))
    ALTER TABLE dbo.Services ADD DurationInHours INT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND object_id = OBJECT_ID('dbo.Services'))
    ALTER TABLE dbo.Services ADD CreatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND object_id = OBJECT_ID('dbo.Services'))
    ALTER TABLE dbo.Services ADD UpdatedBy UNIQUEIDENTIFIER NULL;

-- فهرس مركّب VendorId, Title
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Services_VendorId_Title' AND object_id = OBJECT_ID('dbo.Services'))
    CREATE INDEX IX_Services_VendorId_Title ON dbo.Services(VendorId, Title);

-- تقييد FK بدون Cascade
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Services_Vendors_VendorId')
    ALTER TABLE dbo.Services DROP CONSTRAINT FK_Services_Vendors_VendorId;

ALTER TABLE dbo.Services WITH CHECK
ADD CONSTRAINT FK_Services_Vendors_VendorId
FOREIGN KEY (VendorId) REFERENCES dbo.Vendors(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;
");

            // ===== PRODUCTS =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'ImageUrl' AND object_id = OBJECT_ID('dbo.Products'))
    ALTER TABLE dbo.Products ADD ImageUrl NVARCHAR(500) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'Category' AND object_id = OBJECT_ID('dbo.Products'))
    ALTER TABLE dbo.Products ADD Category NVARCHAR(100) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IsAvailable' AND object_id = OBJECT_ID('dbo.Products'))
    ALTER TABLE dbo.Products ADD IsAvailable BIT NOT NULL CONSTRAINT DF_Products_IsAvailable DEFAULT(1);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND object_id = OBJECT_ID('dbo.Products'))
    ALTER TABLE dbo.Products ADD CreatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND object_id = OBJECT_ID('dbo.Products'))
    ALTER TABLE dbo.Products ADD UpdatedBy UNIQUEIDENTIFIER NULL;

-- فهرس مركّب VendorId, Name
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_VendorId_Name' AND object_id = OBJECT_ID('dbo.Products'))
    CREATE INDEX IX_Products_VendorId_Name ON dbo.Products(VendorId, Name);

-- توحيد FK بدون Cascade
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Products_Vendors_VendorId')
    ALTER TABLE dbo.Products DROP CONSTRAINT FK_Products_Vendors_VendorId;

ALTER TABLE dbo.Products WITH CHECK
ADD CONSTRAINT FK_Products_Vendors_VendorId
FOREIGN KEY (VendorId) REFERENCES dbo.Vendors(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;
");

            // ===== BOOKINGS =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'DepositAmount' AND object_id = OBJECT_ID('dbo.Bookings'))
    ALTER TABLE dbo.Bookings ADD DepositAmount DECIMAL(18,2) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IsRefundableDeposit' AND object_id = OBJECT_ID('dbo.Bookings'))
    ALTER TABLE dbo.Bookings ADD IsRefundableDeposit BIT NOT NULL CONSTRAINT DF_Bookings_IsRefundableDeposit DEFAULT(1);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'TotalAmount' AND object_id = OBJECT_ID('dbo.Bookings'))
    ALTER TABLE dbo.Bookings ADD TotalAmount DECIMAL(18,2) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IsPaid' AND object_id = OBJECT_ID('dbo.Bookings'))
    ALTER TABLE dbo.Bookings ADD IsPaid BIT NOT NULL CONSTRAINT DF_Bookings_IsPaid DEFAULT(0);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND object_id = OBJECT_ID('dbo.Bookings'))
    ALTER TABLE dbo.Bookings ADD CreatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND object_id = OBJECT_ID('dbo.Bookings'))
    ALTER TABLE dbo.Bookings ADD UpdatedBy UNIQUEIDENTIFIER NULL;

-- فهرس عملي VendorId, DateUtc
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Bookings_VendorId_DateUtc' AND object_id = OBJECT_ID('dbo.Bookings'))
    CREATE INDEX IX_Bookings_VendorId_DateUtc ON dbo.Bookings(VendorId, DateUtc);

-- توحيد الـ FKs بدون Cascade
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Services_ServiceId')
    ALTER TABLE dbo.Bookings DROP CONSTRAINT FK_Bookings_Services_ServiceId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Vendors_VendorId')
    ALTER TABLE dbo.Bookings DROP CONSTRAINT FK_Bookings_Vendors_VendorId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Users_CustomerId')
    ALTER TABLE dbo.Bookings DROP CONSTRAINT FK_Bookings_Users_CustomerId;

ALTER TABLE dbo.Bookings WITH CHECK
ADD CONSTRAINT FK_Bookings_Services_ServiceId
FOREIGN KEY (ServiceId) REFERENCES dbo.Services(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;

ALTER TABLE dbo.Bookings WITH CHECK
ADD CONSTRAINT FK_Bookings_Vendors_VendorId
FOREIGN KEY (VendorId) REFERENCES dbo.Vendors(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;

ALTER TABLE dbo.Bookings WITH CHECK
ADD CONSTRAINT FK_Bookings_Users_CustomerId
FOREIGN KEY (CustomerId) REFERENCES dbo.Users(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;
");

            // ===== REVIEWS =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'VendorId' AND object_id = OBJECT_ID('dbo.Reviews'))
    ALTER TABLE dbo.Reviews ADD VendorId UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'IsVisible' AND object_id = OBJECT_ID('dbo.Reviews'))
    ALTER TABLE dbo.Reviews ADD IsVisible BIT NOT NULL CONSTRAINT DF_Reviews_IsVisible DEFAULT(1);

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'CreatedBy' AND object_id = OBJECT_ID('dbo.Reviews'))
    ALTER TABLE dbo.Reviews ADD CreatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'UpdatedBy' AND object_id = OBJECT_ID('dbo.Reviews'))
    ALTER TABLE dbo.Reviews ADD UpdatedBy UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Reviews_VendorId' AND object_id = OBJECT_ID('dbo.Reviews'))
    CREATE INDEX IX_Reviews_VendorId ON dbo.Reviews(VendorId);

-- FK اختياري Reviews -> Vendors بدون Cascade
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Reviews_Vendors_VendorId')
    ALTER TABLE dbo.Reviews DROP CONSTRAINT FK_Reviews_Vendors_VendorId;

ALTER TABLE dbo.Reviews WITH CHECK
ADD CONSTRAINT FK_Reviews_Vendors_VendorId
FOREIGN KEY (VendorId) REFERENCES dbo.Vendors(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;
");

            // ===== NOTIFICATIONS =====
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'Type' AND object_id = OBJECT_ID('dbo.Notifications'))
    ALTER TABLE dbo.Notifications ADD Type NVARCHAR(50) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'ReferenceId' AND object_id = OBJECT_ID('dbo.Notifications'))
    ALTER TABLE dbo.Notifications ADD ReferenceId UNIQUEIDENTIFIER NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notifications_UserId_IsRead' AND object_id = OBJECT_ID('dbo.Notifications'))
    CREATE INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications(UserId, IsRead);

-- توحيد FK Notifications->Users على NO ACTION
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId')
    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_Users_UserId;

ALTER TABLE dbo.Notifications WITH CHECK
ADD CONSTRAINT FK_Notifications_Users_UserId
FOREIGN KEY (UserId1) REFERENCES dbo.Users(Id)
ON DELETE NO ACTION ON UPDATE NO ACTION;
");

            // ===== (اختياري) ضبط أحجام أعمدة لو ما زالت nvarchar(max) ونبغى نقيدها =====
            migrationBuilder.Sql(@"
-- Services.Title إلى NVARCHAR(200) إن كانت max
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Services') AND name='Title' AND max_length = -1)
    ALTER TABLE dbo.Services ALTER COLUMN Title NVARCHAR(200) NOT NULL;

-- Products.Name إلى NVARCHAR(200) إن كانت max
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Products') AND name='Name' AND max_length = -1)
    ALTER TABLE dbo.Products ALTER COLUMN Name NVARCHAR(200) NOT NULL;

-- Vendors.Name إلى NVARCHAR(200) إن كانت max
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Vendors') AND name='Name' AND max_length = -1)
    ALTER TABLE dbo.Vendors ALTER COLUMN Name NVARCHAR(200) NOT NULL;
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // آمن: إسقاط ما أضفناه فقط (بدون المساس بما كان موجوداً قبل)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Vendors_Users_OwnerUserId')
    ALTER TABLE dbo.Vendors DROP CONSTRAINT FK_Vendors_Users_OwnerUserId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Services_Vendors_VendorId')
    ALTER TABLE dbo.Services DROP CONSTRAINT FK_Services_Vendors_VendorId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Products_Vendors_VendorId')
    ALTER TABLE dbo.Products DROP CONSTRAINT FK_Products_Vendors_VendorId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Services_ServiceId')
    ALTER TABLE dbo.Bookings DROP CONSTRAINT FK_Bookings_Services_ServiceId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Vendors_VendorId')
    ALTER TABLE dbo.Bookings DROP CONSTRAINT FK_Bookings_Vendors_VendorId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Bookings_Users_CustomerId')
    ALTER TABLE dbo.Bookings DROP CONSTRAINT FK_Bookings_Users_CustomerId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Reviews_Vendors_VendorId')
    ALTER TABLE dbo.Reviews DROP CONSTRAINT FK_Reviews_Vendors_VendorId;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Notifications_Users_UserId')
    ALTER TABLE dbo.Notifications DROP CONSTRAINT FK_Notifications_Users_UserId;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Vendors_OwnerUserId' AND object_id = OBJECT_ID('dbo.Vendors'))
    DROP INDEX IX_Vendors_OwnerUserId ON dbo.Vendors;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Services_VendorId_Title' AND object_id = OBJECT_ID('dbo.Services'))
    DROP INDEX IX_Services_VendorId_Title ON dbo.Services;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Products_VendorId_Name' AND object_id = OBJECT_ID('dbo.Products'))
    DROP INDEX IX_Products_VendorId_Name ON dbo.Products;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Bookings_VendorId_DateUtc' AND object_id = OBJECT_ID('dbo.Bookings'))
    DROP INDEX IX_Bookings_VendorId_DateUtc ON dbo.Bookings;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Reviews_VendorId' AND object_id = OBJECT_ID('dbo.Reviews'))
    DROP INDEX IX_Reviews_VendorId ON dbo.Reviews;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Notifications_UserId_IsRead' AND object_id = OBJECT_ID('dbo.Notifications'))
    DROP INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications;

-- إسقاط الأعمدة التي أضفناها فقط (اختياري)
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='ProfileImageUrl' AND object_id = OBJECT_ID('dbo.Users')) ALTER TABLE dbo.Users DROP COLUMN ProfileImageUrl;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='LastLoginAt'     AND object_id = OBJECT_ID('dbo.Users')) ALTER TABLE dbo.Users DROP COLUMN LastLoginAt;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='IsLocked'        AND object_id = OBJECT_ID('dbo.Users')) BEGIN ALTER TABLE dbo.Users DROP CONSTRAINT DF_Users_IsLocked; ALTER TABLE dbo.Users DROP COLUMN IsLocked; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='CreatedBy'       AND object_id = OBJECT_ID('dbo.Users')) ALTER TABLE dbo.Users DROP COLUMN CreatedBy;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='UpdatedBy'       AND object_id = OBJECT_ID('dbo.Users')) ALTER TABLE dbo.Users DROP COLUMN UpdatedBy;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='IsActive'        AND object_id = OBJECT_ID('dbo.Vendors')) BEGIN ALTER TABLE dbo.Vendors DROP CONSTRAINT DF_Vendors_IsActive; ALTER TABLE dbo.Vendors DROP COLUMN IsActive; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='LogoUrl'         AND object_id = OBJECT_ID('dbo.Vendors')) ALTER TABLE dbo.Vendors DROP COLUMN LogoUrl;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='AverageRating'   AND object_id = OBJECT_ID('dbo.Vendors')) BEGIN ALTER TABLE dbo.Vendors DROP CONSTRAINT DF_Vendors_AverageRating; ALTER TABLE dbo.Vendors DROP COLUMN AverageRating; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='CreatedBy'       AND object_id = OBJECT_ID('dbo.Vendors')) ALTER TABLE dbo.Vendors DROP COLUMN CreatedBy;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='UpdatedBy'       AND object_id = OBJECT_ID('dbo.Vendors')) ALTER TABLE dbo.Vendors DROP COLUMN UpdatedBy;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='ImageUrl'        AND object_id = OBJECT_ID('dbo.Services')) ALTER TABLE dbo.Services DROP COLUMN ImageUrl;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='Category'        AND object_id = OBJECT_ID('dbo.Services')) ALTER TABLE dbo.Services DROP COLUMN Category;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='DurationInHours' AND object_id = OBJECT_ID('dbo.Services')) ALTER TABLE dbo.Services DROP COLUMN DurationInHours;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='CreatedBy'       AND object_id = OBJECT_ID('dbo.Services')) ALTER TABLE dbo.Services DROP COLUMN CreatedBy;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='UpdatedBy'       AND object_id = OBJECT_ID('dbo.Services')) ALTER TABLE dbo.Services DROP COLUMN UpdatedBy;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='ImageUrl'        AND object_id = OBJECT_ID('dbo.Products')) ALTER TABLE dbo.Products DROP COLUMN ImageUrl;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='Category'        AND object_id = OBJECT_ID('dbo.Products')) ALTER TABLE dbo.Products DROP COLUMN Category;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='IsAvailable'     AND object_id = OBJECT_ID('dbo.Products')) BEGIN ALTER TABLE dbo.Products DROP CONSTRAINT DF_Products_IsAvailable; ALTER TABLE dbo.Products DROP COLUMN IsAvailable; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='CreatedBy'       AND object_id = OBJECT_ID('dbo.Products')) ALTER TABLE dbo.Products DROP COLUMN CreatedBy;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='UpdatedBy'       AND object_id = OBJECT_ID('dbo.Products')) ALTER TABLE dbo.Products DROP COLUMN UpdatedBy;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='DepositAmount'        AND object_id = OBJECT_ID('dbo.Bookings')) ALTER TABLE dbo.Bookings DROP COLUMN DepositAmount;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='IsRefundableDeposit'  AND object_id = OBJECT_ID('dbo.Bookings')) BEGIN ALTER TABLE dbo.Bookings DROP CONSTRAINT DF_Bookings_IsRefundableDeposit; ALTER TABLE dbo.Bookings DROP COLUMN IsRefundableDeposit; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='TotalAmount'          AND object_id = OBJECT_ID('dbo.Bookings')) ALTER TABLE dbo.Bookings DROP COLUMN TotalAmount;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='IsPaid'               AND object_id = OBJECT_ID('dbo.Bookings')) BEGIN ALTER TABLE dbo.Bookings DROP CONSTRAINT DF_Bookings_IsPaid; ALTER TABLE dbo.Bookings DROP COLUMN IsPaid; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='CreatedBy'            AND object_id = OBJECT_ID('dbo.Bookings')) ALTER TABLE dbo.Bookings DROP COLUMN CreatedBy;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='UpdatedBy'            AND object_id = OBJECT_ID('dbo.Bookings')) ALTER TABLE dbo.Bookings DROP COLUMN UpdatedBy;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='VendorId' AND object_id = OBJECT_ID('dbo.Reviews')) ALTER TABLE dbo.Reviews DROP COLUMN VendorId;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='IsVisible' AND object_id = OBJECT_ID('dbo.Reviews')) BEGIN ALTER TABLE dbo.Reviews DROP CONSTRAINT DF_Reviews_IsVisible; ALTER TABLE dbo.Reviews DROP COLUMN IsVisible; END
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='CreatedBy' AND object_id = OBJECT_ID('dbo.Reviews')) ALTER TABLE dbo.Reviews DROP COLUMN CreatedBy;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='UpdatedBy' AND object_id = OBJECT_ID('dbo.Reviews')) ALTER TABLE dbo.Reviews DROP COLUMN UpdatedBy;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='Type'        AND object_id = OBJECT_ID('dbo.Notifications')) ALTER TABLE dbo.Notifications DROP COLUMN Type;
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name='ReferenceId' AND object_id = OBJECT_ID('dbo.Notifications')) ALTER TABLE dbo.Notifications DROP COLUMN ReferenceId;
");
        }
    }
}
