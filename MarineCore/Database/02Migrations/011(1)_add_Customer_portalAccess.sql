USE MarineCoreDB;
GO

-- =========================
-- Adding a portalAccess column in the Customer table
-- This will be used to check if the customer's profile is active before they're allowed to login
-- =========================
ALTER TABLE Customer
ADD portalAccess BIT NOT NULL DEFAULT 1;
GO