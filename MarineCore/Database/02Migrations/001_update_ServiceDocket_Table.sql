USE MarineCoreDB;
GO

-- =========================
-- REMOVE numOfServicedEngines from SERVICE DOCKET
-- =========================
ALTER TABLE ServiceDocket
DROP COLUMN numOfServicedEngines;
GO

-- =========================
-- Rename problemSolved column
-- =========================
EXEC sp_rename 'ServiceDocket.problemSolved', 'problemSolvable', 'COLUMN';


-- ====================
-- Creating a Users table
-- ====================

CREATE TABLE Users (
    UserID INT IDENTITY(001,1) PRIMARY KEY,
    Username VARCHAR(100) NOT NULL UNIQUE,
    UserPassword VARCHAR(255) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
-- ====================
--deleting the password columkn in the customer table
-- ====================

ALTER TABLE Customer
DROP COLUMN password;
GO

-- ============================================
-- Changing the datatype of markup% becuase when I run some insert query it has an Arithmetic overflow error converting numeric to data type numeric.
--============================================
ALTER TABLE Part
ALTER COLUMN markupPercentage DECIMAL(10,2);
GO