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