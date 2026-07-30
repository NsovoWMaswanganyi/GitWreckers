USE MarineCoreDB;
GO

/* Four new customers that will have unaccepted requests*/
INSERT INTO Customer (customerFname, customerLname, emailAddress, cellphoneNo, physicalAddress)
VALUES 
('John', 'Doe', 'john.doe@email.com', '+27 82 111 1111', '123 Main Street, Cape Town'),
('Jane', 'Smith', 'jane.smith@email.com', '+27 83 222 2222', '456 Oak Avenue, Durban'),
('Bob', 'Johnson', 'bob.johnson@email.com', '+27 84 333 3333', '789 Pine Road, Johannesburg'),
('Alice', 'Williams', 'alice.williams@email.com', '+27 85 444 4444', '321 Beach Drive, Port Elizabeth');
GO

/*Service requests for the new customers*/
INSERT INTO ServiceRequest (engineModel, serviceDescription, customerID, serviceRequestStatus, comment)
VALUES
('MDL-A1', 'Engine overheating on startup', 7, 'Pending', NULL),
('MDL-B2', 'Fuel injector not firing', 8, 'Pending', NULL),
('MDL-C3', 'Strange knocking noise', 9, 'Pending', NULL),
('MDL-D4', 'Loss of power at high RPM', 10, 'Pending', NULL);
GO

UPDATE ServiceRequest
SET comment = 'Approved by Mr Marais'
WHERE serviceRequestStatus = 'Accepted' AND comment IS NULL;
GO