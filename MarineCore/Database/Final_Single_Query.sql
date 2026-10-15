-- Lines 1 to 10 Ensure that if we want to run this script multiple times, we don't "create" the database each time
-- The "GO"s are something called Batch separators in SSMS, since we are running multiple queries in one file
USE master;
GO

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'MarineCoreDB')
BEGIN
    CREATE DATABASE MarineCoreDB;
END
GO

-- This might initially show an error, but don't worry, you can execute
USE MarineCoreDB;
GO



-- =========================
-- CUSTOMER
-- =========================
CREATE TABLE Customer (
    customerID INT IDENTITY(1,1) PRIMARY KEY,
    customerFname VARCHAR(50) NOT NULL,
    customerLname VARCHAR(50) NOT NULL,
    emailAddress VARCHAR(100),
    cellphoneNo VARCHAR(20),
    physicalAddress VARCHAR(255),
    password VARCHAR(255)
);
GO


-- =========================
-- ENGINE
-- =========================
CREATE TABLE Engine (
    engineSerialNo VARCHAR(50) PRIMARY KEY,
    modelNo VARCHAR(50),
    yearOfManufacture INT,
    horsePower INT,
    fuelType VARCHAR(50),
    notes VARCHAR(255),
    customerID INT,
    FOREIGN KEY (customerID) REFERENCES Customer(customerID)
);
GO


-- =========================
-- SERVICE REQUEST
-- =========================
CREATE TABLE ServiceRequest (
    serviceID INT IDENTITY(1000,1) PRIMARY KEY,
    engineModel VARCHAR(50),
    serviceDescription VARCHAR(255),
    customerID INT,
    FOREIGN KEY (customerID) REFERENCES Customer(customerID)
);
GO


-- =========================
-- SERVICE
-- =========================
CREATE TABLE Service (
    serviceID INT IDENTITY(1000,1) PRIMARY KEY,
    dateReceived DATE,
    typeOfService VARCHAR(50),
    reasonForService VARCHAR(255),
    estimatedCompletionDate DATE,
    serviceStatus VARCHAR(255),
    engineSerialNo VARCHAR(50),
    FOREIGN KEY (engineSerialNo) REFERENCES Engine(engineSerialNo)
);
GO

-- =========================
-- SERVICE DOCKET
-- =========================
CREATE TABLE ServiceDocket (
    docketID INT IDENTITY(100,1) PRIMARY KEY,
    problemEncountered VARCHAR(255),
    serviceID INT,
    startedDate DATE,
    problemSolved VARCHAR(255),
    endDate DATE,
    numOfServicedEngines INT,
    totalTime INT,
    FOREIGN KEY (serviceID) REFERENCES Service(serviceID)
);
GO

-- =========================
-- SERVICE NOTE
-- =========================
CREATE TABLE ServiceNote (
    noteCode INT IDENTITY(1,1) PRIMARY KEY,
    guideline VARCHAR(255),
    signatur VARCHAR(100),                          -- DISCUSS ======================= REMOVE
    observations VARCHAR(255),
    serviceDate DATE,
    workPerformed VARCHAR(255),
    serviceID INT,
    FOREIGN KEY (serviceID) REFERENCES Service(serviceID)
);
GO

-- =========================
-- PART
-- =========================
CREATE TABLE Part (
    partID INT IDENTITY(200001,1) PRIMARY KEY,
    partName VARCHAR(100),
    unitCost DECIMAL(10,2),
    markupPercentage DECIMAL(5,2),
    quantityInHand INT
);
GO

-- =========================
-- INVOICE
-- =========================
CREATE TABLE Invoice (                  -- Remember attr: method, amount from Payment
    invoiceID INT IDENTITY(1001,1) PRIMARY KEY,
    workshopName VARCHAR(100),
    jobNumberReference VARCHAR(50),
    invoiceDate DATE,
    subTotal DECIMAL(10,2),
    isPayed BIT,
    VAT DECIMAL(10,2),
    totalAmount DECIMAL(10,2),
    customerID INT,
    serviceID INT,
    FOREIGN KEY (customerID) REFERENCES Customer(customerID),
    FOREIGN KEY (serviceID) REFERENCES Service(serviceID)         -- DISCUSS =======================
);
GO

-- =========================
-- PAYMENT
-- =========================
CREATE TABLE Payment (          --Remove this table
    paymentID INT PRIMARY KEY,
    method VARCHAR(50),           
    status VARCHAR(50),
    amount DECIMAL(10,2),
    paymentDate DATE,          
    invoiceID INT,
    FOREIGN KEY (invoiceID) REFERENCES Invoice(invoiceID)
);
GO

-- =========================
-- NOTIFICATION
-- =========================
CREATE TABLE Notification (
    notificationID INT IDENTITY(1,1) PRIMARY KEY,
    jobNumber VARCHAR(50),
    workCompletedSummary VARCHAR(255),
    invoiceAmountDue DECIMAL(10,2),
    customerID INT,
    FOREIGN KEY (customerID) REFERENCES Customer(customerID),
    
);
GO

-- =========================
-- PART USED (ASSOCIATION CLASS)
-- =========================
CREATE TABLE PartUsed (
    docketID INT,
    partID INT,
    quantityUsed INT,
    PRIMARY KEY (docketID, partID),
    FOREIGN KEY (docketID) REFERENCES ServiceDocket(docketID),
    FOREIGN KEY (partID) REFERENCES Part(partID)
);
GO

ALTER TABLE Engine
ADD enginePictureFileName NVARCHAR(255) NULL;
ALTER TABLE Part
ADD partPictureFileName NVARCHAR(255) NULL;

GO


---  ======================== 001

-- =========================
-- REMOVE Signature from SERVICE NOTE
-- =========================
ALTER TABLE ServiceNote
DROP COLUMN signatur;
GO

-- =========================
-- Add atrributes from Payment table to the INVOICE table
-- =========================
ALTER TABLE Invoice
Add method VARCHAR(50), amount DECIMAL(10,2);
GO

-- =========================
-- Remove the PAYMENT table
-- =========================
DROP TABLE Payment;
GO



---  ======================== 002


-- =========================
-- REMOVE numOfServicedEngines from SERVICE DOCKET
-- =========================
ALTER TABLE ServiceDocket
DROP COLUMN numOfServicedEngines;
GO

-- =========================
-- Rename problemSolved column
-- =========================
EXEC sp_rename 'ServiceDocket.problemSolved', 'problemSolvable', 'COLUMN';


-- ====================
-- Creating a Users table
-- ====================

CREATE TABLE Users (
    UserID INT IDENTITY(001,1) PRIMARY KEY,
    Username VARCHAR(100) NOT NULL UNIQUE,
    UserPassword VARCHAR(255) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
-- ====================
--deleting the password column in the customer table
-- ====================

ALTER TABLE Customer
DROP COLUMN password;
GO

-- ============================================
-- Changing the datatype of markup% becuase when I run some insert query it has an Arithmetic overflow error converting numeric to data type numeric.
--============================================
ALTER TABLE Part
ALTER COLUMN markupPercentage DECIMAL(10,2);
GO

---  ======================== 003




INSERT INTO Customer (customerFname, customerLname, emailAddress, cellphoneNo, physicalAddress) VALUES
('Liam', 'Johnson', 'liamjohnson@gmail.com', '+27 82 345 6789', '45 Ocean View Drive, Summerstrand, Port Elizabeth, South Africa'),
('Sophia', 'Miller', 'sophiamiller@yahoo.com', '+27 83 987 6543', '12 Greenfields Avenue, Rondebosch, Cape Town, South Africa'),
('Noah', 'Smith', 'noah2smith@gmail.com', '+27 81 234 5670', '89 Maple Street, Hatfield, Pretoria, South Africa'),
('Emma', 'Brown', 'emmabrown@yahoo.com', '+27 84 765 4321', '77 Rosebank Road, Sandton, Johannesburg, South Africa'),
('Ethan', 'Williams', 'ethan1williams@gmail.com', '+27 82 111 2233', '21 Blue Lagoon Street, Durban North, Durban, South Africa'),
('Ava', 'Taylor', 'avataylor@gmail.com', '+27 83 555 6677', '10 Olive Grove, Stellenbosch, Western Cape, South Africa');
GO


INSERT INTO Engine VALUES
('0T123456', 'MDL-A1', 2018, 150, 'Petrol', 'Compact engine, reliable for small cars', 1,'engine_picture.png'),
('6G4-X-1005452', 'MDL-B2', 2020, 220, 'Diesel', 'High torque, suitable for trucks', 2,'engine_picture.png'),
('1A234567', 'MDL-C3', 2019, 180, 'Hybrid', 'Fuel efficient, eco-friendly design', 3,'engine_picture.png'),
('0F765432', 'MDL-D4', 2021, 300, 'Petrol', 'Performance engine for sports cars', 4,'engine_picture.png'),
('6H5-Y-2006789', 'MDL-E5', 2017, 120, 'Diesel', 'Durable engine, used in utility vehicles', 5,'engine_picture.png'),
('0R987654', 'MDL-F6', 2022, 200, 'Electric', 'Zero emissions, advanced battery system', 3,'engine_picture.png');
GO

INSERT INTO Service VALUES
('2026-05-01', 'Routine Maintenance', 'Annual check-up and oil change', '2026-05-05', 'Completed', '0T123456'),
('2026-05-03', 'Repair', 'Fuel pump malfunction', '2026-05-10', 'Awaiting Parts', '6G4-X-1005452'),
('2026-05-07', 'Inspection', 'Customer reported unusual noise', '2026-05-09', 'In Progress', '1A234567'), -- 1003
('2026-05-10', 'Upgrade', 'Performance tuning requested', '2026-05-15', 'Received', '0F765432'),
('2026-05-12', 'Repair', 'Overheating issue', '2026-05-18', 'In Progress', '6H5-Y-2006789'),
('2026-05-15', 'Routine Maintenance', 'Battery system diagnostics', '2026-05-20', 'Collected', '0R987654'); -- 1005
GO

INSERT INTO ServiceDocket VALUES
('Oil leakage detected during inspection', 1000, '2026-05-01', 'Yes', '2026-05-03', 2),
('Fuel pump failure causing engine stall', 1001, '2026-05-03', 'No', NULL, 0),
('Unusual knocking noise in cylinder', 1002, '2026-05-07', 'Yes', '2026-05-08', 1),
('Performance tuning adjustments required', 1003, '2026-05-10', 'Yes', NULL, 0),
('Overheating due to coolant system blockage', 1004, '2026-05-12', 'Yes', '2026-05-15', 3),
('Battery diagnostics revealed faulty cells', 1005, '2026-05-15', 'Yes', '2026-05-17', 2);
GO

INSERT INTO ServiceNote VALUES
('Follow manufacturer’s maintenance schedule', 'Oil levels low, filter dirty', '2026-05-01', 'Oil and filter replaced', 1000),
('Check fuel system thoroughly', 'Fuel pump not delivering pressure', '2026-05-03', 'Fuel pump removed and tested', 1001),
('Inspect cylinder and piston assembly', 'Knocking noise traced to worn piston ring', '2026-05-07', 'Replaced piston rings', 1002),
('Performance tuning per customer request', 'Engine response slightly delayed', '2026-05-10', 'Adjusted timing and upgraded spark plugs', 1003),
('Coolant system inspection required', 'Radiator partially blocked', '2026-05-12', 'Flushed coolant system and replaced hoses', 1004),
('Battery diagnostics per service plan', 'Two cells showing reduced capacity', '2026-05-15', 'Replaced faulty battery cells', 1005);
GO

INSERT INTO ServiceRequest VALUES
('MDL-A1', 'Routine maintenance including oil and filter replacement', 1),
('MDL-B2', 'Fuel pump repair and system diagnostics', 2),
('MDL-C3', 'Cylinder inspection and piston ring replacement', 3),
('MDL-D4', 'Performance tuning and spark plug upgrade', 4),
('MDL-E5', 'Coolant system flush and hose replacement', 5),
('MDL-F6', 'Battery diagnostics and cell replacement', 3);
GO

INSERT INTO Users (Username, UserPassword) VALUES 
('liamjohnson@gmail.com', 'P@ssw0rd123!'),
('sophiamiller@yahoo.com', 'Qwerty!456'),
('noah2smith@gmail.com', 'SecurePass789#'),
('emmabrown@yahoo.com', 'Brownie$2024'),
('ethan1williams@gmail.com', 'Durban@321'),
('avataylor@yahoo.com', 'WineLover!88');
GO

INSERT INTO Part VALUES
('Check Valve', 395.00, 150.00, 100, 'Check_Valve.jpg'),
('Clutch Dog', 1390.00, 540.00, 100, 'Clutch_Dog.jpg'),
('Connecting Rod Bearing', 390.00, 160.00, 100, 'con_rod_bearing.jpg'),
('Connecting Rod Kit', 1590.00, 610.00, 100, 'Connecting_Rod_Kit.png'),
('Crank Shaft', 7500.00, 2700.00, 100, 'Crank_Shaft.jpg'),
('Cylinder Head Gasket', 563.42, 223.42, 100, 'Cyl_Head_Gasket.png'),
('Cylinder Liner', 1050.00, 430.00, 100, 'Cylinder_liner.webp'),
('Cylinder', 10500.00, 3700.00, 100, 'Cylider.jpg'),
('Engine Camshaft', 0.00, 0.00, 100, 'Engine_Camshaft.png'),
('Fuel Filter', 295.00, 120.00, 100, 'Fuel_Filter.jpg'),
('Fuel Pump Assembly', 1350.00, 520.00, 100, 'Fuel_Pump_Assy.jpg'),
('Gasket Kit', 1850.00, 700.00, 100, 'Gasket_Kit.jpg'),
('Gear Set', 4950.00, 1850.00, 100, 'Gear.jpg'),
('Ignition Coil', 555.00, 210.00, 100, 'Ignition_Coil.jpg'),
('Impeller', 200.00, 90.00, 100, 'Impeller.jpg'),
('Inner Cover, Exhaust', 1480.00, 530.00, 100, 'Inner_Cover_Exhaust.jpg'),
('Needle Bearing', 180.00, 85.00, 0, 'Needle_Bearing.jpg'),
('Nozzle', 145.00, 70.00, 100, 'Nozzle.jpg'),
('Oil Seal', 195.00, 105.00, 100, 'Oil_seal.jpg'),
('Piston Pin Clips', 35.00, 25.00, 100, 'Piston_Pin_Clips.jpg'),
('Piston Ring Set', 450.00, 185.00, 100, 'piston_ringset.jpg'),
('Reed Valve', 320.00, 130.00, 100, 'Reed_valve.jpg'),
('Skeg', 950.00, 400.00, 100, 'Skeg.jpeg'),
('Solenoid', 540.00, 220.00, 100, 'Solenoid.jpg');
GO

-- INSERT INTO Part VALUES ('Battery',2400.00, 2800.00,10,);
-- GO


INSERT INTO PartUsed VALUES 
(100,200019,1), (100, 200012, 1), (100, 200005,1), (102, 200003,1), (102, 200004, 1), (102, 200020,1), (102, 200021,1) , (103, 200016,1),
(104, 200006, 1), (104, 200015,1);
GO



---  ======================== 004


-- =========================
-- Adding a dateLastUpdated column in the Service table in order to keep track of when the update of a service status last occured
-- =========================
ALTER TABLE Service
Add dateLastUpdated datetime2(0);
GO


--  ========================= 005


-- =========================
-- Adding a servicePrice column in the ServiceDocket table
-- =========================
ALTER TABLE ServiceDocket
Add servicePrice DECIMAL(10,2), serviceTypePerformed VARCHAR(50);;
GO

INSERT INTO Invoice VALUES
('MarineCore Auto Workshop',      'MCW-2026-001', '2026-07-01', 5000.00, 1, 750.00, 5750.00, 1, 1000, 'Cash', 5750.00),
('MarineCore Auto Workshop', 'MCW-2026-005', '2026-07-10', 2700.00, 0,  405.00, 3105.00, 5, 1004, NULL, 0.00),
('MarineCore Auto Workshop',      'MCW-2026-006', '2026-07-12', 5000.00, 1, 750.00, 5750.00, 3, 1005, 'Debit Card',  5750.00);
GO

-- =========================
-- Rename problemSolvable column
-- =========================
EXEC sp_rename 'ServiceDocket.problemSolvable', 'problemSolved', 'COLUMN';
GO

UPDATE ServiceDocket SET serviceTypePerformed='Routine Maintenance', problemSolved='Oil leak repaired'  WHERE docketID=100;
UPDATE ServiceDocket SET serviceTypePerformed='Repair', problemSolved='Fuel pump replaced' WHERE docketID=101;
UPDATE ServiceDocket SET serviceTypePerformed='Inspection', problemSolved='Resolved cylinder knocking' WHERE docketID=102;
UPDATE ServiceDocket SET serviceTypePerformed='Upgrade', problemSolved='Performance tuning completed' WHERE docketID=103;
UPDATE ServiceDocket SET serviceTypePerformed='Repair', problemSolved='Cleared coolant system blockage' WHERE docketID=104;
UPDATE ServiceDocket SET serviceTypePerformed='Routine Maintenance', problemSolved='Replaced faulty battery' WHERE docketID=105;
GO

-- ==========================
-- Populating prices in the service table
-- ===========================

UPDATE ServiceDocket SET servicePrice = 5000.00 WHERE serviceTypePerformed = 'Routine Maintenance';
UPDATE ServiceDocket SET servicePrice = 1500.00 WHERE serviceTypePerformed = 'Repair';
UPDATE ServiceDocket SET servicePrice = 2000.00 WHERE serviceTypePerformed = 'Inspection';
UPDATE ServiceDocket SET servicePrice = 3500.00 WHERE serviceTypePerformed = 'Upgrade'; 
UPDATE ServiceDocket SET servicePrice = 1200.00 WHERE serviceTypePerformed = 'Overhaul';
GO



-- =======================
-- remove the typeOfService in the Service table
-- =========================
ALTER TABLE Service
DROP COLUMN typeOfService;
GO

-- ====================
-- Some additional info
-- ====================

INSERT INTO ServiceDocket VALUES ('There were no additional problems except the ones stated.',1004,'2026-07-27','Overhauling','2026-07-31','96','1200.00','Overhaul');
INSERT INTO ServiceDocket VALUES ('There were no additional problems except the ones stated.',1004,'2026-07-28','Repaired','2026-07-29','24','1234.00','Repair');
GO


--- ===================006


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


---  ======================== 007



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


---  ======================== 008



INSERT INTO Engine (engineSerialNo, modelNo, yearOfManufacture, horsePower, fuelType, notes, customerID, enginePictureFileName)
VALUES
('7X8Y9Z-001', 'MDL-A1', 2018, 150, 'Petrol', 'Reliable 4-stroke petrol engine, ideal for leisure and light commercial use', 7, 'engine_picture.png'),
('8A1B2C-002', 'MDL-B2', 2020, 220, 'Diesel', 'Heavy-duty diesel engine with excellent torque for marine applications', 8, 'engine_picture.png'),
('9D3E4F-003', 'MDL-C3', 2019, 180, 'Hybrid', 'Advanced hybrid powertrain offering fuel efficiency and reduced emissions', 9, 'engine_picture.png'),
('0G5H6I-004', 'MDL-D4', 2021, 300, 'Petrol', 'High-performance petrol engine designed for speed and reliability', 10, 'engine_picture.png');
GO


---  ======================== 009


-- =========================
-- Restore customer credentials
-- =========================
-- Customer emailAddress is used as the username for customer authentication.
-- The conditional check keeps the migration safe to run against a database
-- where the column was already restored manually.
IF COL_LENGTH('dbo.Customer', 'password') IS NULL
BEGIN
    ALTER TABLE Customer
    ADD password VARCHAR(255) NULL;
END
GO

-- =========================
-- Move existing customer credentials out of the legacy Users table
-- =========================
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL
BEGIN
    UPDATE Customer
    SET password = Users.UserPassword
    FROM Customer
    INNER JOIN Users ON Customer.emailAddress = Users.Username
    WHERE Customer.password IS NULL;
END
GO


---  ======================== 010

SET NOCOUNT ON;
GO

-- Reset any already-paid invoices so they can be used again for payment testing.
UPDATE Invoice
SET isPayed = NULL,
    method = NULL,
    amount = NULL
WHERE ISNULL(isPayed, 0) = 1;
GO

-- Repair any unpaid test invoices that were created with blank totals.
UPDATE i
SET i.subTotal = CAST(COALESCE(sd.servicePrice, 1500.00) AS DECIMAL(10,2)),
    i.VAT = CAST(ROUND(COALESCE(sd.servicePrice, 1500.00) * 0.15, 2) AS DECIMAL(10,2)),
    i.totalAmount = CAST(ROUND(COALESCE(sd.servicePrice, 1500.00) * 1.15, 2) AS DECIMAL(10,2)),
    i.method = NULL,
    i.amount = NULL,
    i.isPayed = NULL
FROM Invoice i
LEFT JOIN ServiceDocket sd ON sd.serviceID = i.serviceID
WHERE i.subTotal IS NULL
   OR i.VAT IS NULL
   OR i.totalAmount IS NULL;
GO

DECLARE @serviceCount INT = (
    SELECT COUNT(*)
    FROM Service s
    INNER JOIN ServiceDocket sd ON sd.serviceID = s.serviceID
    WHERE sd.servicePrice IS NOT NULL
);

DECLARE @seedDate DATE = '2026-08-11';

;WITH MissingCustomers AS (
    SELECT
        c.customerID,
        ROW_NUMBER() OVER (ORDER BY c.customerID) AS customerRow
    FROM Customer c
    WHERE NOT EXISTS (
        SELECT 1
        FROM Invoice i
        WHERE i.customerID = c.customerID
    )
),
ServicePool AS (
    SELECT
        s.serviceID,
        sd.servicePrice,
        ROW_NUMBER() OVER (ORDER BY s.serviceID) AS serviceRow
    FROM Service s
    INNER JOIN ServiceDocket sd ON sd.serviceID = s.serviceID
    WHERE sd.servicePrice IS NOT NULL
)
INSERT INTO Invoice
(
    workshopName,
    jobNumberReference,
    invoiceDate,
    subTotal,
    isPayed,
    VAT,
    totalAmount,
    customerID,
    serviceID,
    method,
    amount
)
SELECT
    'MarineCore Auto Workshop',
    CONCAT('MCW-2026-', RIGHT('000' + CAST(mc.customerID AS VARCHAR(3)), 3)),
    DATEADD(DAY, mc.customerRow - 1, @seedDate),
    CAST(sp.servicePrice AS DECIMAL(10,2)),
    NULL,
    CAST(ROUND(sp.servicePrice * 0.15, 2) AS DECIMAL(10,2)),
    CAST(ROUND(sp.servicePrice * 1.15, 2) AS DECIMAL(10,2)),
    mc.customerID,
    sp.serviceID,
    NULL,
    NULL
FROM MissingCustomers mc
INNER JOIN ServicePool sp
    ON sp.serviceRow = ((mc.customerRow - 1) % @serviceCount) + 1
WHERE NOT EXISTS (
    SELECT 1
    FROM Invoice existingInvoice
    WHERE existingInvoice.customerID = mc.customerID
      AND existingInvoice.jobNumberReference = CONCAT('MCW-2026-', RIGHT('000' + CAST(mc.customerID AS VARCHAR(3)), 3))
);
GO


---  ======================== 011 v1.0


-- =========================
-- Adding a portalAccess column in the Customer table
-- This will be used to check if the customer's profile is active before they're allowed to login
-- =========================
ALTER TABLE Customer
ADD portalAccess BIT NOT NULL DEFAULT 1;
GO


---  ======================== 011 v2.0


-- =========================
-- Add inactive tracking to CUSTOMER for A700
-- =========================
IF COL_LENGTH('dbo.Customer', 'isInactive') IS NULL
BEGIN
    ALTER TABLE Customer
    ADD isInactive BIT NOT NULL
        CONSTRAINT DF_Customer_isInactive DEFAULT (0);
END
GO

IF COL_LENGTH('dbo.Customer', 'dateFlaggedInactive') IS NULL
BEGIN
    ALTER TABLE Customer
    ADD dateFlaggedInactive DATE NULL;
END
GO

---  ======================== 012

/*
    MarineCore migration
    Adds customer portal access tracking and notification metadata for the
    customer notification centre.
*/

IF COL_LENGTH('dbo.Customer', 'portalAccess') IS NULL
BEGIN
    ALTER TABLE dbo.Customer
    ADD portalAccess BIT NOT NULL
        CONSTRAINT DF_Customer_portalAccess DEFAULT (1);
END;

IF COL_LENGTH('dbo.Notification', 'notificationDate') IS NULL
BEGIN
    ALTER TABLE dbo.Notification
    ADD notificationDate DATETIME NOT NULL
        CONSTRAINT DF_Notification_notificationDate DEFAULT (GETDATE());
END;

IF COL_LENGTH('dbo.Notification', 'isRead') IS NULL
BEGIN
    ALTER TABLE dbo.Notification
    ADD isRead BIT NOT NULL
        CONSTRAINT DF_Notification_isRead DEFAULT (0);
END;

IF COL_LENGTH('dbo.Notification', 'notificationType') IS NULL
BEGIN
    ALTER TABLE dbo.Notification
    ADD notificationType VARCHAR(50) NULL;
END;


---  ======================== 013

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


---  ======================== 014


INSERT INTO Customer VALUES ('Naas','Marais','adminGitWreckers@gmail.com','072 123 4567','WEST. 2009  CAPE TOWN, SOUTH AFRICA', 'GitWreckers',1,0,NULL);


ALTER TABLE dbo.Customer
ADD UserRole NVARCHAR(50) NOT NULL CONSTRAINT DF_Customer_Role DEFAULT 'Customer'; 

---  ======================== 015
EXEC sp_executesql N'
    UPDATE dbo.Customer
SET UserRole = ''Admin''
WHERE EmailAddress = ''adminGitWreckers@gmail.com''; 
';
GO



---  ======================== 016
CREATE TABLE dbo.CommunityForum
(
    ForumID INT IDENTITY(1,1) PRIMARY KEY,
    ForumName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'active',
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT CK_CommunityForum_Status
        CHECK (Status IN ('active','paused','closed','deleted')),

    CONSTRAINT FK_CommunityForum_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityForumMember
(
    ForumID INT NOT NULL,
    CustomerID INT NOT NULL,
    JoinedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT PK_CommunityForumMember
        PRIMARY KEY (ForumID, CustomerID),

    CONSTRAINT FK_CommunityForumMember_Forum
        FOREIGN KEY (ForumID)
        REFERENCES dbo.CommunityForum(ForumID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityForumMember_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityPost
(
    PostID INT IDENTITY(1,1) PRIMARY KEY,
    ForumID INT NOT NULL,
    CustomerID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    AttachmentName NVARCHAR(255) NULL,
    IsPinned BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT FK_CommunityPost_Forum
        FOREIGN KEY (ForumID)
        REFERENCES dbo.CommunityForum(ForumID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityPost_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityReply
(
    ReplyID INT IDENTITY(1,1) PRIMARY KEY,
    PostID INT NOT NULL,
    CustomerID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT FK_CommunityReply_Post
        FOREIGN KEY (PostID)
        REFERENCES dbo.CommunityPost(PostID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityReply_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityAnnouncement
(
    AnnouncementID INT IDENTITY(1,1) PRIMARY KEY,
    ForumID INT NOT NULL,
    CustomerID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    AttachmentName NVARCHAR(255) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT FK_CommunityAnnouncement_Forum
        FOREIGN KEY (ForumID)
        REFERENCES dbo.CommunityForum(ForumID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityAnnouncement_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.DirectMessage
(
    MessageID INT IDENTITY(1,1) PRIMARY KEY,
    SenderCustomerID INT NOT NULL,
    ReceiverCustomerID INT NOT NULL,
    MessageText NVARCHAR(MAX) NOT NULL,
    SentAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    IsRead BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_DirectMessage_Sender
        FOREIGN KEY (SenderCustomerID)
        REFERENCES dbo.Customer(customerID),

    CONSTRAINT FK_DirectMessage_Receiver
        FOREIGN KEY (ReceiverCustomerID)
        REFERENCES dbo.Customer(customerID),

    CONSTRAINT CK_DirectMessage_DifferentUsers
        CHECK (SenderCustomerID <> ReceiverCustomerID)
);
GO

CREATE INDEX IX_CommunityPost_ForumID_CreatedAt
ON dbo.CommunityPost(ForumID, CreatedAt DESC);
GO

CREATE INDEX IX_CommunityReply_PostID_CreatedAt
ON dbo.CommunityReply(PostID, CreatedAt ASC);
GO

CREATE INDEX IX_DirectMessage_Conversation
ON dbo.DirectMessage
(
    SenderCustomerID,
    ReceiverCustomerID,
    SentAt
);
GO


---  ======================== 017

ALTER TABLE DirectMessage
ADD IsSystemMessage BIT NOT NULL DEFAULT 0;

DROP TABLE Users;

ALTER TABLE CommunityAnnouncement DROP COLUMN UpdatedAt;

---  ======================== 018


ALTER TABLE CommunityForumMember
ADD TermsAccepted BIT NOT NULL DEFAULT 0;

---  ======================== 019
EXEC sp_executesql N'
    UPDATE CommunityForumMember
    SET TermsAccepted = 1;
';
GO


---  ======================== 020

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
