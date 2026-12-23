-- Create DBDMM database matching MDMM.edmx
IF DB_ID(N'DBDMM') IS NULL
BEGIN
    CREATE DATABASE [DBDMM];
END
GO

USE [DBDMM];
GO

IF OBJECT_ID(N'dbo.TB_Customers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_Customers] (
        [ID]          INT            IDENTITY(1,1) NOT NULL,
        [FullName]    NVARCHAR(MAX)  NULL,
        [PhoneNumber] NVARCHAR(50)   NULL,
        [Address]     NVARCHAR(MAX)  NULL,
        [Debit]       FLOAT          NULL,
        [DateAndTime] DATETIME       NULL,
        CONSTRAINT [PK_TB_Customers] PRIMARY KEY CLUSTERED ([ID] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.TB_Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_Suppliers] (
        [ID]          INT            IDENTITY(1,1) NOT NULL,
        [FullName]    NVARCHAR(MAX)  NULL,
        [PhoneNumber] NVARCHAR(50)   NULL,
        [Address]     NVARCHAR(MAX)  NULL,
        [Debit]       FLOAT          NULL,
        [DateAndTime] DATETIME       NULL,
        CONSTRAINT [PK_TB_Suppliers] PRIMARY KEY CLUSTERED ([ID] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.TB_Debit_Customer', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_Debit_Customer] (
        [ID]           INT            IDENTITY(1,1) NOT NULL,
        [ID_Supplier]  INT            NULL,
        [SupplierName] NVARCHAR(MAX)  NULL,
        [FullName]     NVARCHAR(MAX)  NULL,
        [Debit]        FLOAT          NULL,
        [DateAndTime]  DATETIME       NULL,
        CONSTRAINT [PK_TB_Debit_Customer] PRIMARY KEY CLUSTERED ([ID] ASC),
        CONSTRAINT [FK_TB_Debit_Customer_TB_Customers] FOREIGN KEY ([ID_Supplier])
            REFERENCES [dbo].[TB_Customers] ([ID]) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.TB_Debit_Supplier', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_Debit_Supplier] (
        [ID]           INT            IDENTITY(1,1) NOT NULL,
        [ID_Supplier]  INT            NULL,
        [SupplierName] NVARCHAR(MAX)  NULL,
        [FullName]     NVARCHAR(MAX)  NULL,
        [Debit]        FLOAT          NULL,
        [DateAndTime]  DATETIME       NULL,
        CONSTRAINT [PK_TB_Debit_Supplier] PRIMARY KEY CLUSTERED ([ID] ASC),
        CONSTRAINT [FK_TB_Debit_Supplier_TB_Suppliers] FOREIGN KEY ([ID_Supplier])
            REFERENCES [dbo].[TB_Suppliers] ([ID]) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.TB_PaymentCustomers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_PaymentCustomers] (
        [ID]           INT            IDENTITY(1,1) NOT NULL,
        [ID_Supplier]  INT            NULL,
        [SupplierName] NVARCHAR(MAX)  NULL,
        [Payment]      FLOAT          NULL,
        [DateAndTime]  DATETIME       NULL,
        CONSTRAINT [PK_TB_PaymentCustomers] PRIMARY KEY CLUSTERED ([ID] ASC),
        CONSTRAINT [FK_TB_PaymentCustomers_TB_Customers] FOREIGN KEY ([ID_Supplier])
            REFERENCES [dbo].[TB_Customers] ([ID])
    );
END
GO

IF OBJECT_ID(N'dbo.TB_PaymentSupplier', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_PaymentSupplier] (
        [ID]           INT            IDENTITY(1,1) NOT NULL,
        [ID_Supplier]  INT            NULL,
        [SupplierName] NVARCHAR(MAX)  NULL,
        [Payment]      FLOAT          NULL,
        [DateAndTime]  DATETIME       NULL,
        CONSTRAINT [PK_TB_PaymentSupplier] PRIMARY KEY CLUSTERED ([ID] ASC),
        CONSTRAINT [FK_TB_PaymentSupplier_TB_Suppliers] FOREIGN KEY ([ID_Supplier])
            REFERENCES [dbo].[TB_Suppliers] ([ID]) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.TB_User', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TB_User] (
        [ID]          INT           IDENTITY(1,1) NOT NULL,
        [FullName]    NVARCHAR(50)  NULL,
        [UserName]    NVARCHAR(50)  NULL,
        [Password]    NVARCHAR(50)  NULL,
        [Role]        NVARCHAR(50)  NULL,
        [DateAndTime] DATETIME      NULL,
        CONSTRAINT [PK_TB_User] PRIMARY KEY CLUSTERED ([ID] ASC)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[TB_User] WHERE [UserName] = N'admin')
BEGIN
    INSERT INTO [dbo].[TB_User] ([FullName], [UserName], [Password], [Role], [DateAndTime])
    VALUES (N'Administrator', N'admin', N'admin', N'مدير', GETDATE());
END
GO
