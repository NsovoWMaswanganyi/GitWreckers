USE MarineCoreDB;
GO

--  DELETE INVOICES FOR INCOMPLETE SERVICES

DELETE i
FROM Invoice i
INNER JOIN Service s ON i.serviceID = s.serviceID
WHERE s.serviceStatus NOT IN ('Completed', 'Collected');
GO

-- SET PASSWORDS FOR CUSTOMERS WITH NULL PASSWORDS

UPDATE Customer SET password = 'AvaTaylor@123' WHERE customerID = 6 AND password IS NULL;
UPDATE Customer SET password = 'JohnDoe@123' WHERE customerID = 7 AND password IS NULL;
UPDATE Customer SET password = 'JaneSmith@123' WHERE customerID = 8 AND password IS NULL;
UPDATE Customer SET password = 'BobJohnson@123' WHERE customerID = 9 AND password IS NULL;
UPDATE Customer SET password = 'AliceW@123' WHERE customerID = 10 AND password IS NULL;
GO