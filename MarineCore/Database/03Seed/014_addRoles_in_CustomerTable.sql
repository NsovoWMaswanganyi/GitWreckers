USE MarineCoreDB;
GO

INSERT INTO Customer VALUES ('Admin','GitWreckers','adminGitWreckers@gmail.com','+27 123 266 7897','12 Oak Avenue, Durban','GitWreckers',0,NULL,1);


ALTER TABLE dbo.Customer
ADD UserRole NVARCHAR(50) NOT NULL CONSTRAINT DF_Customer_Role DEFAULT 'Customer';


UPDATE dbo.Customer
SET UserRole = 'Admin'
WHERE EmailAddress = 'adminGitWreckers@gmail.com'; 
