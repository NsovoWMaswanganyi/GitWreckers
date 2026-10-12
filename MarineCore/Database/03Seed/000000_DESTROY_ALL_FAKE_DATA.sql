USE MarineCoreDB;
GO

-- 1. Disable all foreign key constraints
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT ALL";

-- 2. Clear all data from every table
EXEC sp_MSforeachtable "DELETE FROM ?";

-- REVISED STEP 3: Resets identity back to its original design default
EXEC sp_MSforeachtable "
    IF OBJECTPROPERTY(OBJECT_ID('?'), 'IsUserTable') = 1 
       AND EXISTS(SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID('?'))
    BEGIN
        -- This looks at your original CREATE TABLE design and uses that specific starting number
        DECLARE @seed_value INT = (SELECT IDENT_SEED('?'));
        DBCC CHECKIDENT ('?', RESEED, @seed_value) WITH NO_INFOMSGS;
    END
";

-- 4. Re-enable all foreign key constraints
EXEC sp_MSforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL";

INSERT INTO Customer VALUES ('Naas','Marais','adminGitWreckers@gmail.com','072 123 4567','WEST. 2009  CAPE TOWN, SOUTH AFRICA', 'GitWreckers',1,0,NULL,'Admin');
