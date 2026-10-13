USE MarineCoreDB;
GO

-- 1. Disable all foreign key constraints
EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';

-- 2. Clear all data from every table
EXEC sp_MSforeachtable 'DELETE FROM ?';

-- 3. Resets identity back so the NEXT insert matches the original design default
EXEC sp_MSforeachtable '
    IF OBJECTPROPERTY(OBJECT_ID(''?''), ''IsUserTable'') = 1 
       AND EXISTS(SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID(''?''))
    BEGIN
        -- Get the original starting seed (e.g., 100)
        DECLARE @seed_value INT = (SELECT IDENT_SEED(''?''));
        
        -- Subtract 1 so that the very next insert increments perfectly into the exact starting seed
        DECLARE @reseed_target INT = @seed_value - 1;
        
        DBCC CHECKIDENT (''?'', RESEED, @reseed_target) WITH NO_INFOMSGS;
    END
';

-- 4. Re-enable all foreign key constraints
EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';



----Check the order in your DB before running----------
INSERT INTO Customer VALUES ('Naas','Marais','adminGitWreckers@gmail.com','072 123 4567','WEST. 2009  CAPE TOWN, SOUTH AFRICA', 'GitWreckers',1,0,NULL,'Admin');
