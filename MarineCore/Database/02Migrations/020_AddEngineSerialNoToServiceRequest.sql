Use MarineCoreDB
ALTER TABLE ServiceRequest
ADD engineSerialNo VARCHAR(50) NULL;
GO

UPDATE sr
SET sr.engineSerialNo = e.engineSerialNo
FROM ServiceRequest sr
INNER JOIN Engine e ON e.customerID = sr.customerID
WHERE sr.engineSerialNo IS NULL;
GO

ALTER TABLE ServiceRequest
ADD CONSTRAINT FK_ServiceRequest_Engine
FOREIGN KEY (engineSerialNo) REFERENCES Engine(engineSerialNo);
GO