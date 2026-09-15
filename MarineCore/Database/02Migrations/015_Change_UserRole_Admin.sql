USE MarineCoreDB;
GO
UPDATE dbo.Customer
SET UserRole = 'Admin'
WHERE EmailAddress = 'adminGitWreckers@gmail.com'; 