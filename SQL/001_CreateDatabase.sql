-- =============================================
-- BlazorERP - Mini ERP Framework Database Schema
-- Dynamic Field Definitions stored in DB
-- Soft Delete support
-- =============================================

-- 1) System Tables (Metadata)
-- =============================================

-- Stores table definitions (like Odoo ir.model)
CREATE TABLE sys_Tables (
    TableId         INT IDENTITY(1,1) PRIMARY KEY,
    TableName       NVARCHAR(128) NOT NULL UNIQUE,   -- internal name e.g. 'Customers'
    DisplayName     NVARCHAR(256) NOT NULL,           -- shown in UI e.g. 'العملاء'
    IconCss         NVARCHAR(100) NULL,               -- Bootstrap icon class
    IsDeleted       BIT NOT NULL DEFAULT 0,
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt       DATETIME NULL
);

-- Stores field/column definitions per table (like Odoo ir.model.fields)
CREATE TABLE sys_Fields (
    FieldId         INT IDENTITY(1,1) PRIMARY KEY,
    TableId         INT NOT NULL REFERENCES sys_Tables(TableId),
    FieldName       NVARCHAR(128) NOT NULL,           -- internal column name
    DisplayName     NVARCHAR(256) NOT NULL,           -- label in UI
    FieldType       NVARCHAR(50) NOT NULL,            -- 'string','int','decimal','date','datetime','bool','lookup'
    MaxLength       INT NULL,
    IsRequired      BIT NOT NULL DEFAULT 0,
    IsVisible       BIT NOT NULL DEFAULT 1,           -- show in grid
    IsEditable      BIT NOT NULL DEFAULT 1,           -- show in form
    DisplayOrder    INT NOT NULL DEFAULT 0,
    DefaultValue    NVARCHAR(500) NULL,
    LookupTableId   INT NULL REFERENCES sys_Tables(TableId),  -- for lookup fields
    LookupDisplayField NVARCHAR(128) NULL,
    IsDeleted       BIT NOT NULL DEFAULT 0,
    UNIQUE(TableId, FieldName)
);

-- Dynamic data storage table
CREATE TABLE sys_Data (
    DataId          BIGINT IDENTITY(1,1) PRIMARY KEY,
    TableId         INT NOT NULL REFERENCES sys_Tables(TableId),
    IsDeleted       BIT NOT NULL DEFAULT 0,
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE(),
    CreatedBy       INT NULL,
    UpdatedAt       DATETIME NULL,
    UpdatedBy       INT NULL
);

-- Stores field values (EAV pattern)
CREATE TABLE sys_DataValues (
    DataValueId     BIGINT IDENTITY(1,1) PRIMARY KEY,
    DataId          BIGINT NOT NULL REFERENCES sys_Data(DataId),
    FieldId         INT NOT NULL REFERENCES sys_Fields(FieldId),
    FieldValue      NVARCHAR(MAX) NULL,
    UNIQUE(DataId, FieldId)
);

-- 2) Menu System
-- =============================================
CREATE TABLE sys_Menus (
    MenuId          INT IDENTITY(1,1) PRIMARY KEY,
    ParentMenuId    INT NULL REFERENCES sys_Menus(MenuId),
    Title           NVARCHAR(256) NOT NULL,
    Url             NVARCHAR(500) NULL,
    IconCss         NVARCHAR(100) NULL,
    TableId         INT NULL REFERENCES sys_Tables(TableId),  -- links to dynamic table
    DisplayOrder    INT NOT NULL DEFAULT 0,
    IsDeleted       BIT NOT NULL DEFAULT 0
);

-- 3) Authentication & Authorization
-- =============================================
CREATE TABLE sys_Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    Username        NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(256) NOT NULL,
    FullName        NVARCHAR(256) NOT NULL,
    Email           NVARCHAR(256) NULL,
    IsActive        BIT NOT NULL DEFAULT 1,
    IsDeleted       BIT NOT NULL DEFAULT 0,
    CreatedAt       DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE sys_Roles (
    RoleId          INT IDENTITY(1,1) PRIMARY KEY,
    RoleName        NVARCHAR(100) NOT NULL UNIQUE,
    Description     NVARCHAR(500) NULL,
    IsDeleted       BIT NOT NULL DEFAULT 0
);

CREATE TABLE sys_UserRoles (
    UserRoleId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId          INT NOT NULL REFERENCES sys_Users(UserId),
    RoleId          INT NOT NULL REFERENCES sys_Roles(RoleId),
    UNIQUE(UserId, RoleId)
);

-- Permissions: which role can do what on which table
CREATE TABLE sys_Permissions (
    PermissionId    INT IDENTITY(1,1) PRIMARY KEY,
    RoleId          INT NOT NULL REFERENCES sys_Roles(RoleId),
    TableId         INT NOT NULL REFERENCES sys_Tables(TableId),
    CanView         BIT NOT NULL DEFAULT 0,
    CanCreate       BIT NOT NULL DEFAULT 0,
    CanEdit         BIT NOT NULL DEFAULT 0,
    CanDelete       BIT NOT NULL DEFAULT 0,
    UNIQUE(RoleId, TableId)
);

-- 4) Indexes
-- =============================================
CREATE INDEX IX_sys_Fields_TableId ON sys_Fields(TableId);
CREATE INDEX IX_sys_Data_TableId ON sys_Data(TableId) WHERE IsDeleted = 0;
CREATE INDEX IX_sys_DataValues_DataId ON sys_DataValues(DataId);
CREATE INDEX IX_sys_DataValues_FieldId ON sys_DataValues(FieldId);
CREATE INDEX IX_sys_Menus_ParentMenuId ON sys_Menus(ParentMenuId);
CREATE INDEX IX_sys_Permissions_RoleId ON sys_Permissions(RoleId);

-- 5) Seed Data
-- =============================================

-- Admin role
INSERT INTO sys_Roles (RoleName, Description) VALUES (N'Admin', N'مدير النظام - صلاحيات كاملة');
INSERT INTO sys_Roles (RoleName, Description) VALUES (N'User', N'مستخدم عادي - صلاحيات محدودة');

-- Admin user (password: admin123)
INSERT INTO sys_Users (Username, PasswordHash, FullName, Email)
VALUES (N'admin', N'AQAAAAEAACcQAAAAEH1234567890admin', N'مدير النظام', N'admin@blazorerp.com');

INSERT INTO sys_UserRoles (UserId, RoleId) VALUES (1, 1);

-- =============================================
-- Sample ERP Tables: Customers, Products, Orders
-- =============================================

-- Customers Table Definition
INSERT INTO sys_Tables (TableName, DisplayName, IconCss) VALUES (N'Customers', N'العملاء', N'bi-people');
DECLARE @CustomersTableId INT = SCOPE_IDENTITY();

INSERT INTO sys_Fields (TableId, FieldName, DisplayName, FieldType, MaxLength, IsRequired, DisplayOrder)
VALUES 
    (@CustomersTableId, N'Name', N'اسم العميل', N'string', 200, 1, 1),
    (@CustomersTableId, N'Phone', N'رقم الهاتف', N'string', 20, 0, 2),
    (@CustomersTableId, N'Email', N'البريد الإلكتروني', N'string', 200, 0, 3),
    (@CustomersTableId, N'Address', N'العنوان', N'string', 500, 0, 4),
    (@CustomersTableId, N'City', N'المدينة', N'string', 100, 0, 5),
    (@CustomersTableId, N'Notes', N'ملاحظات', N'string', 1000, 0, 6);

-- Products Table Definition
INSERT INTO sys_Tables (TableName, DisplayName, IconCss) VALUES (N'Products', N'المنتجات', N'bi-box-seam');
DECLARE @ProductsTableId INT = SCOPE_IDENTITY();

INSERT INTO sys_Fields (TableId, FieldName, DisplayName, FieldType, MaxLength, IsRequired, DisplayOrder)
VALUES 
    (@ProductsTableId, N'ProductName', N'اسم المنتج', N'string', 200, 1, 1),
    (@ProductsTableId, N'SKU', N'كود المنتج', N'string', 50, 0, 2),
    (@ProductsTableId, N'Price', N'السعر', N'decimal', NULL, 1, 3),
    (@ProductsTableId, N'Quantity', N'الكمية', N'int', NULL, 0, 4),
    (@ProductsTableId, N'Category', N'الفئة', N'string', 100, 0, 5),
    (@ProductsTableId, N'Description', N'الوصف', N'string', 1000, 0, 6);

-- Orders Table Definition
INSERT INTO sys_Tables (TableName, DisplayName, IconCss) VALUES (N'Orders', N'الطلبات', N'bi-cart');
DECLARE @OrdersTableId INT = SCOPE_IDENTITY();

INSERT INTO sys_Fields (TableId, FieldName, DisplayName, FieldType, MaxLength, IsRequired, DisplayOrder)
VALUES 
    (@OrdersTableId, N'OrderNumber', N'رقم الطلب', N'string', 50, 1, 1),
    (@OrdersTableId, N'CustomerId', N'العميل', N'lookup', NULL, 1, 2),
    (@OrdersTableId, N'OrderDate', N'تاريخ الطلب', N'date', NULL, 1, 3),
    (@OrdersTableId, N'TotalAmount', N'المبلغ الإجمالي', N'decimal', NULL, 0, 4),
    (@OrdersTableId, N'Status', N'الحالة', N'string', 50, 0, 5),
    (@OrdersTableId, N'Notes', N'ملاحظات', N'string', 1000, 0, 6);

-- Update lookup field for Orders.CustomerId
UPDATE sys_Fields SET LookupTableId = @CustomersTableId, LookupDisplayField = N'Name'
WHERE TableId = @OrdersTableId AND FieldName = N'CustomerId';

-- Employees Table Definition
INSERT INTO sys_Tables (TableName, DisplayName, IconCss) VALUES (N'Employees', N'الموظفين', N'bi-person-badge');
DECLARE @EmployeesTableId INT = SCOPE_IDENTITY();

INSERT INTO sys_Fields (TableId, FieldName, DisplayName, FieldType, MaxLength, IsRequired, DisplayOrder)
VALUES 
    (@EmployeesTableId, N'EmployeeName', N'اسم الموظف', N'string', 200, 1, 1),
    (@EmployeesTableId, N'Position', N'المسمى الوظيفي', N'string', 100, 0, 2),
    (@EmployeesTableId, N'Department', N'القسم', N'string', 100, 0, 3),
    (@EmployeesTableId, N'HireDate', N'تاريخ التعيين', N'date', NULL, 0, 4),
    (@EmployeesTableId, N'Salary', N'الراتب', N'decimal', NULL, 0, 5),
    (@EmployeesTableId, N'Phone', N'رقم الهاتف', N'string', 20, 0, 6);

-- Menu Items
INSERT INTO sys_Menus (Title, Url, IconCss, DisplayOrder) VALUES (N'الرئيسية', N'/', N'bi-house', 1);
INSERT INTO sys_Menus (Title, Url, IconCss, DisplayOrder) VALUES (N'إدارة البيانات', NULL, N'bi-database', 2);

DECLARE @DataMenuId INT = SCOPE_IDENTITY();
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, TableId, DisplayOrder) VALUES (@DataMenuId, N'العملاء', N'/table/', N'bi-people', @CustomersTableId, 1);
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, TableId, DisplayOrder) VALUES (@DataMenuId, N'المنتجات', N'/table/', N'bi-box-seam', @ProductsTableId, 2);
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, TableId, DisplayOrder) VALUES (@DataMenuId, N'الطلبات', N'/table/', N'bi-cart', @OrdersTableId, 3);
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, TableId, DisplayOrder) VALUES (@DataMenuId, N'الموظفين', N'/table/', N'bi-person-badge', @EmployeesTableId, 4);

INSERT INTO sys_Menus (Title, Url, IconCss, DisplayOrder) VALUES (N'الإعدادات', NULL, N'bi-gear', 3);
DECLARE @SettingsMenuId INT = SCOPE_IDENTITY();
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, DisplayOrder) VALUES (@SettingsMenuId, N'إدارة الجداول', N'/admin/tables', N'bi-table', 1);
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, DisplayOrder) VALUES (@SettingsMenuId, N'إدارة المستخدمين', N'/admin/users', N'bi-person-gear', 2);
INSERT INTO sys_Menus (ParentMenuId, Title, Url, IconCss, DisplayOrder) VALUES (@SettingsMenuId, N'الصلاحيات', N'/admin/permissions', N'bi-shield-lock', 3);

-- Permissions for Admin role (full access to all tables)
INSERT INTO sys_Permissions (RoleId, TableId, CanView, CanCreate, CanEdit, CanDelete)
SELECT 1, TableId, 1, 1, 1, 1 FROM sys_Tables;

-- Permissions for User role (view only)
INSERT INTO sys_Permissions (RoleId, TableId, CanView, CanCreate, CanEdit, CanDelete)
SELECT 2, TableId, 1, 0, 0, 0 FROM sys_Tables;

-- Sample Data: Customers
INSERT INTO sys_Data (TableId, CreatedBy) VALUES (@CustomersTableId, 1);
DECLARE @CustDataId1 BIGINT = SCOPE_IDENTITY();
INSERT INTO sys_DataValues (DataId, FieldId, FieldValue)
SELECT @CustDataId1, FieldId, 
    CASE FieldName 
        WHEN 'Name' THEN N'أحمد محمد'
        WHEN 'Phone' THEN N'0501234567'
        WHEN 'Email' THEN N'ahmed@example.com'
        WHEN 'Address' THEN N'شارع الملك فهد'
        WHEN 'City' THEN N'الرياض'
        WHEN 'Notes' THEN N'عميل مميز'
    END
FROM sys_Fields WHERE TableId = @CustomersTableId;

INSERT INTO sys_Data (TableId, CreatedBy) VALUES (@CustomersTableId, 1);
DECLARE @CustDataId2 BIGINT = SCOPE_IDENTITY();
INSERT INTO sys_DataValues (DataId, FieldId, FieldValue)
SELECT @CustDataId2, FieldId,
    CASE FieldName 
        WHEN 'Name' THEN N'فاطمة علي'
        WHEN 'Phone' THEN N'0559876543'
        WHEN 'Email' THEN N'fatima@example.com'
        WHEN 'Address' THEN N'شارع التحلية'
        WHEN 'City' THEN N'جدة'
        WHEN 'Notes' THEN N''
    END
FROM sys_Fields WHERE TableId = @CustomersTableId;

-- Sample Data: Products
INSERT INTO sys_Data (TableId, CreatedBy) VALUES (@ProductsTableId, 1);
DECLARE @ProdDataId1 BIGINT = SCOPE_IDENTITY();
INSERT INTO sys_DataValues (DataId, FieldId, FieldValue)
SELECT @ProdDataId1, FieldId,
    CASE FieldName 
        WHEN 'ProductName' THEN N'لابتوب ديل'
        WHEN 'SKU' THEN N'DELL-001'
        WHEN 'Price' THEN N'3500.00'
        WHEN 'Quantity' THEN N'25'
        WHEN 'Category' THEN N'إلكترونيات'
        WHEN 'Description' THEN N'لابتوب ديل انسبايرون 15'
    END
FROM sys_Fields WHERE TableId = @ProductsTableId;

INSERT INTO sys_Data (TableId, CreatedBy) VALUES (@ProductsTableId, 1);
DECLARE @ProdDataId2 BIGINT = SCOPE_IDENTITY();
INSERT INTO sys_DataValues (DataId, FieldId, FieldValue)
SELECT @ProdDataId2, FieldId,
    CASE FieldName 
        WHEN 'ProductName' THEN N'طابعة HP'
        WHEN 'SKU' THEN N'HP-002'
        WHEN 'Price' THEN N'850.00'
        WHEN 'Quantity' THEN N'50'
        WHEN 'Category' THEN N'إلكترونيات'
        WHEN 'Description' THEN N'طابعة HP ليزر'
    END
FROM sys_Fields WHERE TableId = @ProductsTableId;

PRINT N'✅ Database schema created and seeded successfully!';
GO
