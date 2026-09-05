USE MarineCoreDB;
GO

INSERT INTO Customer VALUES ('Admin','GitWreckers','adminGitWreckers@gmail.com','+27 123 266 7897','12 Oak Avenue, Durban','GitWreckers',1,0,NULL);


ALTER TABLE dbo.Customer
ADD UserRole NVARCHAR(50) NOT NULL CONSTRAINT DF_Customer_Role DEFAULT 'Customer';


UPDATE dbo.Customer
SET UserRole = 'Admin'
WHERE EmailAddress = 'adminGitWreckers@gmail.com';   -- change to your admin's email

