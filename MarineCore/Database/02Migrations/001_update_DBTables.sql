USE MarineCoreDB;
GO

-- =========================
-- REMOVE Signature from SERVICE NOTE
-- =========================
ALTER TABLE ServiceNote
DROP COLUMN signatur;
GO

-- =========================
-- Add atrributes from Payment table to the INVOICE table
-- =========================
ALTER TABLE Invoice
Add method VARCHAR(50), amount DECIMAL(10,2);
GO

-- =========================
-- Remove the PAYMENT table
-- =========================
DROP TABLE Payment;
GO

-- =========================
-- Add a picture attribute to the PART table
-- =========================
ALTER TABLE Part
Add pictureOfPart VARBINARY(MAX);
GO

-- =========================
-- Add a picture attribute to the ENGINE table
-- =========================
ALTER TABLE Engine
Add pictureOfEngine VARBINARY(MAX);
GO