USE MarineCoreDB;
GO

ALTER TABLE ServiceRequest
ADD serviceRequestStatus VARCHAR(50) DEFAULT 'Pending';
GO

ALTER TABLE ServiceRequest
ADD comment VARCHAR(500);
GO

/*Setting service requests that are already in the service table to "Accepted"*/
UPDATE ServiceRequest
SET serviceRequestStatus = 'Accepted'
WHERE serviceID IN (SELECT serviceID FROM Service);
GO