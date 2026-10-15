USE MarineCoreDB;
GO

INSERT INTO Customer VALUES ('Naas','Marais','adminGitWreckers@gmail.com','072 123 4567','WEST. 2009  CAPE TOWN, SOUTH AFRICA', 'GitWreckers',1,0,NULL);


ALTER TABLE dbo.Customer
ADD UserRole NVARCHAR(50) NOT NULL CONSTRAINT DF_Customer_Role DEFAULT 'Customer';

