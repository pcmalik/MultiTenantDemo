-- 1. Create the database
CREATE DATABASE MultiTenantDemo;
GO
USE MultiTenantDemo;
GO

-- 2. Create Products table (OrganizationId removed)
CREATE TABLE Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    TenantId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);

-- 3. Add default TenantId from session
ALTER TABLE Products
ADD CONSTRAINT DF_Products_TenantId
DEFAULT CAST(SESSION_CONTEXT(N'TenantId') AS UNIQUEIDENTIFIER) FOR TenantId;
GO

-- This function checks if the row's TenantId matches the session's TenantId
CREATE FUNCTION dbo.fn_ProductAccess(@TenantId UNIQUEIDENTIFIER)
RETURNS TABLE
WITH SCHEMABINDING
AS
RETURN
    SELECT 1 AS AccessAllowed
    WHERE @TenantId = CAST(SESSION_CONTEXT(N'TenantId') AS UNIQUEIDENTIFIER);
GO

-- 5. Create RLS Policy
CREATE SECURITY POLICY dbo.ProductsSecurityPolicy
ADD FILTER PREDICATE dbo.fn_ProductAccess(TenantId)
    ON dbo.Products
WITH (STATE = ON);
GO

-- 6. Add Block Predicates
-- This prevents users from inserting or updating rows to a TenantId they don't own
ALTER SECURITY POLICY dbo.ProductsSecurityPolicy
ADD BLOCK PREDICATE dbo.fn_ProductAccess(TenantId)
    ON dbo.Products
    AFTER INSERT;
GO

ALTER SECURITY POLICY dbo.ProductsSecurityPolicy
ADD BLOCK PREDICATE dbo.fn_ProductAccess(TenantId)
    ON dbo.Products
    BEFORE UPDATE;
GO

ALTER SECURITY POLICY dbo.ProductsSecurityPolicy
ADD BLOCK PREDICATE dbo.fn_ProductAccess(TenantId)
    ON dbo.Products
    BEFORE DELETE;
GO