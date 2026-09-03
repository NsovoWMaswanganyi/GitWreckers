USE MarineCoreDB;
GO

-- =========================
-- Add inactive tracking to CUSTOMER for A700
-- =========================
IF COL_LENGTH('dbo.Customer', 'isInactive') IS NULL
BEGIN
    ALTER TABLE Customer
    ADD isInactive BIT NOT NULL
        CONSTRAINT DF_Customer_isInactive DEFAULT (0);
END
GO

IF COL_LENGTH('dbo.Customer', 'dateFlaggedInactive') IS NULL
BEGIN
    ALTER TABLE Customer
    ADD dateFlaggedInactive DATE NULL;
END
GO
