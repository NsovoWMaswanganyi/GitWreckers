USE MarineCoreDB;
GO

-- =========================
-- Restore customer credentials
-- =========================
-- Customer emailAddress is used as the username for customer authentication.
-- The conditional check keeps the migration safe to run against a database
-- where the column was already restored manually.
IF COL_LENGTH('dbo.Customer', 'password') IS NULL
BEGIN
    ALTER TABLE Customer
    ADD password VARCHAR(255) NULL;
END
GO

-- =========================
-- Move existing customer credentials out of the legacy Users table
-- =========================
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
BEGIN
    UPDATE Customer
    SET password = Users.UserPassword
    FROM Customer
    INNER JOIN Users ON Customer.emailAddress = Users.Username
    WHERE Customer.password IS NULL;
END
GO
