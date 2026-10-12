USE MarineCoreDB;
GO

-- 1. Disable all foreign key constraints
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT ALL";

-- 2. Clear all data from every table
EXEC sp_MSforeachtable "DELETE FROM ?";

-- 3. Resets auto-increment seed counters back to 1
EXEC sp_MSforeachtable "DBCC CHECKIDENT ('?', RESEED, 0)";

-- 4. Re-enable all foreign key constraints
EXEC sp_MSforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL";

INSERT INTO Customer VALUES ('Naas','Marais','adminGitWreckers@gmail.com','072 123 4567','WEST. 2009  CAPE TOWN, SOUTH AFRICA', 'GitWreckers',1,0,NULL,'Admin');
