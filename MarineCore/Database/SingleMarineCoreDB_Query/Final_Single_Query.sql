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

-- =======================
-- remove the typeOfService in the Service table
-- =========================
ALTER TABLE Service
DROP COLUMN typeOfService;
GO

ALTER TABLE ServiceRequest
ADD serviceRequestStatus VARCHAR(50) DEFAULT 'Pending';
GO

ALTER TABLE ServiceRequest
ADD comment VARCHAR(500);
GO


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


ALTER TABLE dbo.Customer
ADD UserRole NVARCHAR(50) NOT NULL CONSTRAINT DF_Customer_Role DEFAULT 'Customer'; 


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

ALTER TABLE ServiceRequest
ADD engineSerialNo VARCHAR(50) NULL;
GO
ALTER TABLE ServiceRequest
ADD CONSTRAINT FK_ServiceRequest_Engine
FOREIGN KEY (engineSerialNo) REFERENCES Engine(engineSerialNo);
GO

-- =========================
-- Rename problemSolvable column
-- =========================
EXEC sp_rename 'ServiceDocket.problemSolvable', 'problemSolved', 'COLUMN';
GO

SET IDENTITY_INSERT Customer ON;

INSERT INTO Customer
    (customerID, customerFname, customerLname, emailAddress, cellphoneNo,
     physicalAddress, password, portalAccess, isInactive,
     dateFlaggedInactive, UserRole)
VALUES
(1,  'Naas',     'Marais',        'adminGitWreckers@gmail.com',   '072 123 4567',   'WEST. 2009 CAPE TOWN, SOUTH AFRICA',                                    'GitWreckers',    1, 0, NULL, 'Admin'),
(2,  'Liam',     'Johnson',       'liamjohnson@gmail.com',        '+27 82 345 6789','45 Ocean View Drive, Summerstrand, Port Elizabeth, South Africa',       'P@ssw0rd123!',   1, 0, NULL, 'Customer'),
(3,  'Sophia',   'Miller',        'sophiamiller@yahoo.com',       '+27 83 987 6543','12 Greenfields Avenue, Rondebosch, Cape Town, South Africa',           'Qwerty!456',     1, 0, NULL, 'Customer'),
(4,  'Noah',     'Smith',         'noah2smith@gmail.com',         '+27 81 234 5670','89 Maple Street, Hatfield, Pretoria, South Africa',                    'SecurePass789#', 1, 0, NULL, 'Customer'),
(5,  'Emma',     'Brown',         'emmabrown@yahoo.com',          '+27 84 765 4321','77 Rosebank Road, Sandton, Johannesburg, South Africa',                'Brownie$2024',   1, 0, NULL, 'Customer'),
(6,  'Ethan',    'Williams',      'ethan1williams@gmail.com',     '+27 82 111 2233','21 Blue Lagoon Street, Durban North, Durban, South Africa',            'Durban@321',     1, 0, NULL, 'Customer'),
(7,  'Ava',      'Taylor',        'avataylor@gmail.com',          '+27 83 555 6677','10 Olive Grove, Stellenbosch, Western Cape, South Africa',             'AvaTaylor@123',  1, 0, NULL, 'Customer'),
(8,  'John',     'Doe',           'john.doe@email.com',           '+27 82 111 1111','123 Main Street, Cape Town, South Africa',                             'JohnDoe@123',    1, 0, NULL, 'Customer'),
(9,  'Jane',     'Smith',         'jane.smith@email.com',         '+27 83 222 2222','456 Oak Avenue, Durban, South Africa',                                 'JaneSmith@123',  1, 0, NULL, 'Customer'),
(10, 'Bob',      'Johnson',       'bob.johnson@email.com',        '+27 84 333 3333','789 Pine Road, Johannesburg, South Africa',                            'BobJohnson@123', 1, 0, NULL, 'Customer'),
(11, 'Alice',    'Williams',      'alice.williams@email.com',     '+27 85 444 4444','321 Beach Drive, Port Elizabeth, South Africa',                        'AliceW@123',     1, 0, NULL, 'Customer'),
(12, 'Thandiwe', 'Naidoo',        'thandiwe.naidoo@gmail.com',    '+27 82 447 8891','18 Umhlanga Rocks Drive, Umhlanga, Durban, South Africa',              'Thandi#2026',    1, 0, NULL, 'Customer'),
(13, 'Sipho',    'van der Merwe', 'sipho.vdmerwe@outlook.com',    '+27 83 512 3344','7 Vineyard Close, Newlands, Cape Town, South Africa',                  'Sipho@Secure9',  1, 0, NULL, 'Customer'),
(14, 'Lerato',   'Pillay',        'lerato.pillay@yahoo.com',      '+27 84 668 7702','42 Lynnwood Road, Menlyn, Pretoria, South Africa',                     'Lerato!2026',    1, 0, NULL, 'Customer'),
(15, 'Bongani',  'Botha',         'bongani.botha@webmail.co.za',  '+27 81 339 2210','63 Bosmansdam Road, Milnerton, Cape Town, South Africa',               'Bongani$2026',   1, 0, NULL, 'Customer'),
(16, 'Zanele',   'Adams',         'zanele.adams@gmail.com',       '+27 82 774 5566','25 Florida Road, Morningside, Durban, South Africa',                   'Zanele@Adams7',  1, 0, NULL, 'Customer'),
(17, 'Kagiso',   'Pretorius',     'kagiso.pretorius@outlook.com', '+27 83 901 4422','5 Nelson Mandela Drive, Bloemfontein, Free State, South Africa',       'Kagiso#2026',    1, 0, NULL, 'Customer'),
(18, 'Nomvula',  'Fourie',        'nomvula.fourie@gmail.com',     '+27 84 218 6633','9 Richefond Circle, Ridgeside, Umhlanga, KwaZulu-Natal, South Africa', 'Nomvula!88',     1, 0, NULL, 'Customer'),
(19, 'Tshepo',   'Daniels',       'tshepo.daniels@yahoo.com',     '+27 81 556 7788','112 Govan Mbeki Avenue, Port Elizabeth, Eastern Cape, South Africa',   'Tshepo@D2026',   1, 0, NULL, 'Customer'),
(20, 'Ayanda',   'Chetty',        'ayanda.chetty@gmail.com',      '+27 82 330 1199','34 Peter Place, Bryanston, Johannesburg, South Africa',                'Ayanda#2026',    1, 0, NULL, 'Customer');

SET IDENTITY_INSERT Customer OFF;
GO


INSERT INTO Engine
    (engineSerialNo, modelNo, yearOfManufacture, horsePower, fuelType, notes, customerID, enginePictureFileName)
VALUES
('0T123456',      'MDL-A1', 2018, 150, 'Petrol',   'Compact engine, reliable for small cars',             2, 'engine_picture.png'),
('6G4-X-1005452', 'MDL-B2', 2020, 220, 'Diesel',   'High torque, suitable for trucks',                    3, 'honda.webp'),
('1A234567',      'MDL-C3', 2019, 180, 'Hybrid',   'Fuel efficient, eco-friendly design',                 4, 'engine_picture.png'),
('0F765432',      'MDL-D4', 2021, 300, 'Petrol',   'Performance engine for sports cars',                  5, 'main_d.jpg'),
('6H5-Y-2006789', 'MDL-E5', 2017, 120, 'Diesel',   'Durable engine, used in utility vehicles',            6, 'engine_picture.png'),
('0R987654',      'MDL-F6', 2022, 200, 'Electric', 'Zero emissions, advanced battery system',             4, 'Mercury-Boat.webp'),
('7X8Y9Z-001',    'MDL-A1', 2018, 150, 'Petrol',   'Reliable 4-stroke, ideal for leisure and light use',  7, 'engine_picture.png'),
('8A1B2C-002',    'MDL-B2', 2020, 220, 'Diesel',   'Heavy-duty diesel, excellent torque for marine use',  8, 'yamaha.jpg'),
('9D3E4F-003',    'MDL-C3', 2019, 180, 'Hybrid',   'Advanced hybrid powertrain, low emissions',           9, 'engine_picture.png'),
('0G5H6I-004',    'MDL-D4', 2021, 300, 'Petrol',   'High-performance petrol engine for speed and power', 10, NULL),
('NEW-ENG-001', 'MDL-B2', 2020, 220, 'Diesel', 'Customer-reported rattle on cold start; request declined after inspection.', 12, 'engine_picture.png'),
('NEW-ENG-002', 'MDL-C3', 2019, 180, 'Hybrid', 'Awaiting cooling-system parts; on order from supplier.',                     13, NULL),
('NEW-ENG-003', 'MDL-D4', 2021, 300, 'Petrol', 'Performance service completed; invoice outstanding.',                        14, 'main_d.jpg');
GO


SET IDENTITY_INSERT ServiceRequest ON;

INSERT INTO ServiceRequest
    (serviceID, engineModel, serviceDescription, customerID, serviceRequestStatus, comment, engineSerialNo)
VALUES
(1000, 'MDL-A1', 'Annual routine maintenance and oil change.',               2, 'Accepted', 'Approved by Mr Marais', '0T123456'),
(1001, 'MDL-B2', 'Fuel pump repair and system diagnostics.',                 3, 'Accepted', 'Approved by Mr Marais', '6G4-X-1005452'),
(1002, 'MDL-C3', 'Cylinder head inspection for knocking noise.',             4, 'Accepted', 'Approved by Mr Marais', '1A234567'),
(1003, 'MDL-D4', 'Performance tuning and ignition system upgrade.',          5, 'Accepted', 'Approved by Mr Marais', '0F765432'),
(1004, 'MDL-E5', 'Cooling system flush and hose replacement.',               6, 'Accepted', 'Approved by Mr Marais', '6H5-Y-2006789'),
(1005, 'MDL-F6', 'Battery diagnostics and cell replacement.',                4, 'Accepted', 'Approved by Mr Marais', '0R987654'),
(1006, 'MDL-A1', 'Gearbox vibration at cruise. Requires inspection.',        7, 'Accepted', 'Approved by Mr Marais', '7X8Y9Z-001'),
(1007, 'MDL-B2', 'Overheating after 30 minutes of use. Cooling system check.', 8, 'Pending', NULL, '8A1B2C-002'),
(1008, 'MDL-C3', 'Pre-trip full inspection before long voyage.',               9, 'Pending', NULL, '9D3E4F-003'),
(1009, 'MDL-D4', 'Extended storage preparation and winterisation.',           10, 'Pending', NULL, '0G5H6I-004'),
(1010, 'MDL-B2', 'Rattle on cold start. Requesting inspection.',              12, 'Declined', 'Declined by Mr Marais — engine within normal operating tolerance.', 'NEW-ENG-001'),
(1011, 'MDL-C3', 'Cooling system service and thermostat replacement.',        13, 'Accepted', 'Approved by Mr Marais',                                              'NEW-ENG-002'),
(1012, 'MDL-D4', 'Full performance service and ignition inspection.',         14, 'Accepted', 'Approved by Mr Marais',                                              'NEW-ENG-003');

SET IDENTITY_INSERT ServiceRequest OFF;
GO


SET IDENTITY_INSERT Service ON;

INSERT INTO Service
    (serviceID, dateReceived, reasonForService, estimatedCompletionDate, serviceStatus, engineSerialNo, dateLastUpdated)
VALUES
(1000, '2026-05-01', 'Annual check-up and oil change',                     '2026-05-05', 'Collected',   '0T123456',      '2026-05-05 16:00:00'),
(1001, '2026-05-03', 'Fuel pump malfunction',                              '2026-05-10', 'Completed',   '6G4-X-1005452', '2026-05-10 14:30:00'),
(1002, '2026-05-07', 'Customer reported unusual knocking noise',           '2026-05-09', 'Completed',   '1A234567',      '2026-05-09 11:00:00'),
(1003, '2026-05-10', 'Performance tuning requested',                       '2026-05-15', 'Collected',   '0F765432',      '2026-05-15 17:00:00'),
(1004, '2026-05-12', 'Overheating issue',                                  '2026-05-18', 'Completed',   '6H5-Y-2006789', '2026-05-18 12:00:00'),
(1005, '2026-05-15', 'Battery system diagnostics',                         '2026-05-20', 'Completed',   '0R987654',      '2026-05-20 09:00:00'),
(1006, '2026-10-08', 'Gearbox inspection for vibration at cruise',         '2026-10-15', 'In Progress', '7X8Y9Z-001',    '2026-10-10 08:30:00'),
(1007, '2026-10-06', 'Cooling system service; thermostat replacement required.', '2026-10-18', 'Awaiting Parts', 'NEW-ENG-002', '2026-10-10 10:15:00'),
(1008, '2026-10-01', 'Full performance service and ignition inspection.',         '2026-10-06', 'Completed',      'NEW-ENG-003', '2026-10-06 15:30:00');

SET IDENTITY_INSERT Service OFF;
GO


SET IDENTITY_INSERT ServiceDocket ON;

INSERT INTO ServiceDocket
    (docketID, problemEncountered, serviceID, startedDate, problemSolved, endDate,
     totalTime, servicePrice, serviceTypePerformed)
VALUES
-- Service 1000: Routine service with follow-up re-check
(100, 'Oil leakage detected during initial inspection.',                        1000, '2026-05-01', 'Oil leak repaired; oil and filter replaced.',        '2026-05-03', 24, 5000.00, 'Routine Maintenance'),
(101, 'Follow-up inspection to confirm leak was fully resolved.',               1000, '2026-05-04', 'No further leakage; system sealed correctly.',        '2026-05-04',  2,  500.00, 'Inspection'),

-- Service 1001: Fuel pump repair + post-repair test
(102, 'Fuel pump failure causing engine stall.',                                1001, '2026-05-03', 'Fuel pump removed and replaced.',                     '2026-05-09', 36, 1500.00, 'Repair'),
(103, 'Post-repair pressure test and test drive.',                              1001, '2026-05-10', 'Fuel system operating within specification.',         '2026-05-10',  4,  300.00, 'Inspection'),

-- Service 1002: Knock diagnosis + piston ring swap + road test
(104, 'Unusual knocking noise in cylinder.',                                    1002, '2026-05-07', 'Knock traced to worn piston ring.',                   '2026-05-07', 12, 2000.00, 'Inspection'),
(105, 'Piston ring replacement.',                                               1002, '2026-05-08', 'Piston rings replaced.',                              '2026-05-08',  8,  800.00, 'Repair'),
(106, 'Post-repair road test and noise verification.',                          1002, '2026-05-09', 'No abnormal noise; engine running smoothly.',         '2026-05-09',  3,  400.00, 'Inspection'),

-- Service 1003: Performance tuning + dyno verification
(107, 'Performance tuning adjustments required.',                               1003, '2026-05-10', 'Timing and ignition tuned.',                          '2026-05-14', 30, 3500.00, 'Upgrade'),
(108, 'Dyno verification and final spark plug check.',                          1003, '2026-05-15', 'Output within target specification.',                 '2026-05-15',  5,  500.00, 'Inspection'),

-- Service 1004: Coolant flush + hose swap + pressure test
(109, 'Overheating due to coolant system blockage.',                            1004, '2026-05-12', 'Coolant system flushed; blockage cleared.',           '2026-05-14', 20, 1500.00, 'Repair'),
(110, 'Replace worn coolant hoses.',                                            1004, '2026-05-15', 'Coolant hoses replaced.',                             '2026-05-15',  4,  500.00, 'Repair'),
(111, 'Cooling system pressure test.',                                          1004, '2026-05-18', 'Pressure holds; no leaks detected.',                  '2026-05-18',  2,  300.00, 'Inspection'),

-- Service 1005: Battery diagnostics + cell replacement
(112, 'Battery diagnostics revealed faulty cells.',                             1005, '2026-05-15', 'Faulty battery cells identified.',                    '2026-05-15',  8, 5000.00, 'Routine Maintenance'),
(113, 'Replacement of faulty battery cells and retest.',                        1005, '2026-05-17', 'Battery replaced; system retested successfully.',     '2026-05-17', 12, 1500.00, 'Repair'),

-- Service 1006: Gearbox inspection (in progress)
(114, 'Vibration at cruise traced to gearbox misalignment.',                    1006, '2026-10-08', NULL,                                                  NULL,          8, 1200.00, 'Inspection'),
(115, 'Cooling system not pressurising; thermostat suspected faulty.',          1007, '2026-10-06', NULL,                                                  NULL,          6, 1800.00, 'Repair'),
(116, 'Performance service required at customer request.',                      1008, '2026-10-01', 'Full performance service completed.',                 '2026-10-05', 28, 4200.00, 'Routine Maintenance'),
(117, 'Post-service ignition check and road test.',                             1008, '2026-10-06', 'Ignition verified; road test passed.',                '2026-10-06',  4,  600.00, 'Inspection');

SET IDENTITY_INSERT ServiceDocket OFF;
GO


SET IDENTITY_INSERT ServiceNote ON;

INSERT INTO ServiceNote
    (noteCode, guideline, observations, serviceDate, workPerformed, serviceID)
VALUES
-- Docket 100 (service 1000) — 2 notes
(1,  'Follow the manufacturers recommended maintenance schedule.', 'Oil levels low; filter heavily contaminated.',        '2026-05-01', 'Drained old oil; replaced oil filter and oil.',                    1000),
(2,  'Check for leaks after oil change.',                          'Minor seepage at oil seal.',                          '2026-05-02', 'Replaced oil seal; topped up oil.',                                1000),

-- Docket 101 (service 1000) — 1 note
(3,  'Verify oil system integrity.',                               'No leaks after 24-hour observation.',                 '2026-05-04', 'Confirmed no leaks; system pressure normal.',                      1000),

-- Docket 102 (service 1001) — 2 notes
(4,  'Diagnose fuel delivery failure.',                            'Fuel pump pressure below specification.',             '2026-05-03', 'Removed fuel pump for bench test.',                                1001),
(5,  'Replace fuel pump and reseal system.',                       'Pump confirmed faulty.',                              '2026-05-06', 'Installed new fuel pump assembly; resealed fittings.',             1001),

-- Docket 103 (service 1001) — 1 note
(6,  'Post-repair verification.',                                  'Fuel pressure within specification.',                 '2026-05-10', 'Test drive completed; no stalls.',                                 1001),

-- Docket 104 (service 1002) — 1 note
(7,  'Investigate knocking noise source.',                         'Knock traced to worn piston ring on cylinder 3.',     '2026-05-07', 'Cylinder head removed for inspection.',                            1002),

-- Docket 105 (service 1002) — 1 note
(8,  'Replace piston ring set.',                                   'Ring replacement required.',                          '2026-05-08', 'Replaced piston ring set on cylinder 3.',                          1002),

-- Docket 106 (service 1002) — 1 note
(9,  'Road test after repair.',                                    'No abnormal noise detected.',                         '2026-05-09', 'Vehicle road tested; engine operating normally.',                  1002),

-- Docket 107 (service 1003) — 1 note
(10, 'Tune ignition timing per performance specification.',        'Timing slightly retarded; spark plugs fouled.',       '2026-05-14', 'Adjusted timing; installed upgraded spark plugs.',                 1003),

-- Docket 108 (service 1003) — 1 note
(11, 'Dyno verification.',                                         'Output reached target within tolerance.',             '2026-05-15', 'Dyno verified; no further tuning required.',                        1003),

-- Docket 109 (service 1004) — 1 note
(12, 'Flush coolant system.',                                      'Radiator partially blocked with debris.',             '2026-05-14', 'Coolant system flushed; blockage cleared.',                        1004),

-- Docket 110 (service 1004) — 1 note
(13, 'Replace coolant hoses.',                                     'Hose cracks found during inspection.',                '2026-05-15', 'Replaced upper and lower coolant hoses.',                          1004),

-- Docket 111 (service 1004) — 1 note
(14, 'Pressure test cooling system.',                              'System pressurised to spec.',                         '2026-05-18', 'Pressure test passed; no leaks.',                                  1004),

-- Docket 112 (service 1005) — 1 note
(15, 'Battery diagnostics.',                                       'Two cells showing reduced capacity.',                 '2026-05-15', 'Confirmed cell degradation; battery replacement recommended.',     1005),

-- Docket 113 (service 1005) — 1 note
(16, 'Replace battery cells and retest.',                          'Battery replaced with new unit.',                     '2026-05-17', 'Installed new battery; electrical system retested.',              1005),

-- Docket 114 (service 1006) — 1 note
(17, 'Inspect gearbox mounts and shaft alignment.',                'Gearbox mounts showing signs of wear.',               '2026-10-08', 'Replaced worn mounts; alignment to be checked on reassembly.',     1006);

SET IDENTITY_INSERT ServiceNote OFF;
GO


SET IDENTITY_INSERT Part ON;

INSERT INTO Part
    (partID, partName, unitCost, markupPercentage, quantityInHand, partPictureFileName)
VALUES
(200001, 'Check Valve',             395.00,  150.00, 100, 'Check_Valve.jpg'),
(200002, 'Clutch Dog',             1390.00,  540.00, 100, 'Clutch_Dog.jpg'),
(200003, 'Connecting Rod Bearing',  390.00,  160.00, 100, 'con_rod_bearing.jpg'),
(200004, 'Connecting Rod Kit',     1590.00,  610.00, 100, 'Connecting_Rod_Kit.png'),
(200005, 'Crank Shaft',            7500.00, 2700.00, 100, 'Crank_Shaft.jpg'),
(200006, 'Cylinder Head Gasket',    563.42,  223.42, 100, 'Cyl_Head_Gasket.png'),
(200007, 'Cylinder Liner',         1050.00,  430.00, 100, 'Cylinder_liner.webp'),
(200008, 'Cylinder',              10500.00, 3700.00, 100, 'Cylider.jpg'),
(200009, 'Engine Camshaft',            0.00,    0.00, 100, 'Engine_Camshaft.png'),
(200010, 'Fuel Filter',              295.00,  120.00, 100, 'Fuel_Filter.jpg'),
(200011, 'Fuel Pump Assembly',      1350.00,  520.00, 100, 'Fuel_Pump_Assy.jpg'),
(200012, 'Gasket Kit',              1850.00,  700.00, 100, 'Gasket_Kit.jpg'),
(200013, 'Gear Set',                4950.00, 1850.00, 100, 'Gear.jpg'),
(200014, 'Ignition Coil',            555.00,  210.00, 100, 'Ignition_Coil.jpg'),
(200015, 'Impeller',                 200.00,   90.00, 100, 'Impeller.jpg'),
(200016, 'Inner Cover, Exhaust',    1480.00,  530.00, 100, 'Inner_Cover_Exhaust.jpg'),
(200017, 'Needle Bearing',           180.00,   85.00,   0, 'Needle_Bearing.jpg'),
(200018, 'Nozzle',                   145.00,   70.00, 100, 'Nozzle.jpg'),
(200019, 'Oil Seal',                 195.00,  105.00, 100, 'Oil_seal.jpg'),
(200020, 'Piston Pin Clips',          35.00,   25.00, 100, 'Piston_Pin_Clips.jpg'),
(200021, 'Piston Ring Set',          450.00,  185.00, 100, 'piston_ringset.jpg'),
(200022, 'Reed Valve',               320.00,  130.00, 100, 'Reed_valve.jpg'),
(200023, 'Skeg',                     950.00,  400.00, 100, 'Skeg.jpeg'),
(200024, 'Solenoid',                 540.00,  220.00, 100, 'Solenoid.jpg');

SET IDENTITY_INSERT Part OFF;
GO


INSERT INTO PartUsed (docketID, partID, quantityUsed)
VALUES
-- Docket 100 (routine service)
(100, 200019, 2),  -- Oil Seal x2
(100, 200010, 1),  -- Fuel Filter x1
(100, 200012, 1),  -- Gasket Kit x1

-- Docket 101 (post-service re-check) — only one oil seal
(101, 200019, 1),

-- Docket 102 (fuel pump replacement)
(102, 200011, 1),  -- Fuel Pump Assembly x1
(102, 200019, 1),  -- Oil Seal x1

-- Docket 103 (post-repair test) — filter replaced as part of test
(103, 200010, 1),  -- Fuel Filter x1

-- Docket 104 (knock diagnosis) — full internal work
(104, 200003, 1),  -- Connecting Rod Bearing x1
(104, 200004, 1),  -- Connecting Rod Kit x1
(104, 200020, 1),  -- Piston Pin Clips x1
(104, 200021, 1),  -- Piston Ring Set x1

-- Docket 105 (piston ring swap)
(105, 200021, 1),  -- Piston Ring Set x1

-- Docket 106 (road test) — no parts, just verification
-- (skipped)

-- Docket 107 (performance tuning)
(107, 200016, 1),  -- Inner Cover, Exhaust x1

-- Docket 108 (dyno verification) — nozzle replaced
(108, 200018, 1),  -- Nozzle x1

-- Docket 109 (coolant flush)
(109, 200006, 1),  -- Cylinder Head Gasket x1
(109, 200015, 1),  -- Impeller x1

-- Docket 110 (hose replacement)
(110, 200015, 1),  -- Impeller x1

-- Docket 111 (pressure test) — seals replaced
(111, 200019, 2),  -- Oil Seal x2

-- Docket 112 (battery diagnostics)
(112, 200012, 1),  -- Gasket Kit x1

-- Docket 113 (cell replacement)
(113, 200012, 1),  -- Gasket Kit x1
(113, 200019, 1),  -- Oil Seal x1

-- Docket 114 (gearbox inspection)
(114, 200001, 1),  -- Check Valve x1
(115, 200015, 1),  -- Impeller x1
(115, 200019, 2),  -- Oil Seal x2

-- Docket 116 (performance service)
(116, 200014, 4),  -- Ignition Coil x4
(116, 200010, 1),  -- Fuel Filter x1
(116, 200012, 1),  -- Gasket Kit x1

-- Docket 117 (verification)
(117, 200018, 1);  -- Nozzle x1
GO


SET IDENTITY_INSERT Invoice ON;

INSERT INTO Invoice
    (invoiceID, workshopName, jobNumberReference, invoiceDate, subTotal, isPayed, VAT,
     totalAmount, customerID, serviceID, method, amount)
VALUES
(1001, 'MarineCore Auto Workshop', 'MCW-2026-001', '2026-05-06', 8230.00,  1, 1234.50,  9464.50,  2, 1000, 'Cash',       9464.50),
(1002, 'MarineCore Auto Workshop', 'MCW-2026-002', '2026-05-11', 3640.00,  1,  546.00,  4186.00,  3, 1001, 'EFT',        4186.00),
(1003, 'MarineCore Auto Workshop', 'MCW-2026-003', '2026-05-10', 6115.00,  1,  917.25,  7032.25,  4, 1002, 'Cash',       7032.25),
(1004, 'MarineCore Auto Workshop', 'MCW-2026-004', '2026-05-16', 5625.00,  1,  843.75,  6468.75,  5, 1003, 'Debit Card', 6468.75),
(1005, 'MarineCore Auto Workshop', 'MCW-2026-005', '2026-05-19', 3653.42,  1,  548.01,  4201.43,  6, 1004, 'EFT',        4201.43),
(1006, 'MarineCore Auto Workshop', 'MCW-2026-006', '2026-05-21', 10395.00, 1, 1559.25, 11954.25,  4, 1005, 'Cash',      11954.25),
(1007, 'MarineCore Auto Workshop', 'MCW-2026-010', '2026-10-07', 9310.00,  0, 1396.50, 10706.50, 14, 1008, NULL,           NULL);

SET IDENTITY_INSERT Invoice OFF;
GO
INSERT INTO Notification
    (jobNumber, workCompletedSummary, invoiceAmountDue, customerID,
     notificationDate, isRead, notificationType)
VALUES
('INVFIN-1001', 'Invoice MCW-2026-001 for R9464.50 is ready to download.',    9464.50,  2, '2026-05-06 16:00:00', 1, 'Invoice Finalized'),
('INVFIN-1002', 'Invoice MCW-2026-002 for R4186.00 is ready to download.',    4186.00,  3, '2026-05-11 16:00:00', 1, 'Invoice Finalized'),
('INVFIN-1003', 'Invoice MCW-2026-003 for R7032.25 is ready to download.',    7032.25,  4, '2026-05-10 16:00:00', 1, 'Invoice Finalized'),
('INVFIN-1004', 'Invoice MCW-2026-004 for R6468.75 is ready to download.',    6468.75,  5, '2026-05-16 16:00:00', 1, 'Invoice Finalized'),
('INVFIN-1005', 'Invoice MCW-2026-005 for R4201.43 is ready to download.',    4201.43,  6, '2026-05-19 16:00:00', 1, 'Invoice Finalized'),
('INVFIN-1006', 'Invoice MCW-2026-006 for R11954.25 is ready to download.',  11954.25,  4, '2026-05-21 16:00:00', 1, 'Invoice Finalized'),
('INVFIN-1007', 'Invoice MCW-2026-010 for R10706.50 is ready to download.',  10706.50, 14, '2026-10-07 16:00:00', 0, 'Invoice Finalized'),
('AGING-SRV-1006', 'Service SRV-1006 (7X8Y9Z-001) has been ''In Progress'' for over 3 days.', 0.00, 7, '2026-10-14 08:00:00', 0, 'Service Aging'),
('REQ-1007', 'Your service request for engine 8A1B2C-002 has been received and is pending review.', 0.00, 8,  '2026-10-14 09:00:00', 0, 'Service Request'),
('REQ-1008', 'Your service request for engine 9D3E4F-003 has been received and is pending review.', 0.00, 9,  '2026-10-14 09:15:00', 0, 'Service Request'),
('REQ-1009', 'Your service request for engine 0G5H6I-004 has been received and is pending review.', 0.00, 10, '2026-10-15 09:30:00', 0, 'Service Request'),
('WELCOME-12', 'Welcome to MarineCore. Your customer portal account is ready.', 0.00, 12, '2026-10-01 08:00:00', 1, 'Welcome'),
('WELCOME-13', 'Welcome to MarineCore. Your customer portal account is ready.', 0.00, 13, '2026-10-01 08:00:00', 1, 'Welcome'),
('WELCOME-14', 'Welcome to MarineCore. Your customer portal account is ready.', 0.00, 14, '2026-10-01 08:00:00', 1, 'Welcome'),
-- Customer 12 — declined request notification
('REQ-1010', 'Your service request for engine NEW-ENG-001 has been reviewed and declined. Contact the workshop for details.', 0.00, 12, '2026-10-09 10:00:00', 0, 'Service Request'),

-- Customer 13 — aging service (awaiting parts > 3 days)
('AGING-SRV-1007', 'Service SRV-1007 (NEW-ENG-002) has been ''Awaiting Parts'' for over 3 days.', 0.00, 13, '2026-10-14 08:00:00', 0, 'Service Aging'),

-- Customer 14 — invoice finalised, unpaid
('INVFIN-1007', 'Invoice MCW-2026-010 for R5520.00 is ready to download.', 5520.00, 14, '2026-10-07 16:00:00', 0, 'Invoice Finalized');
GO
GO


SET IDENTITY_INSERT CommunityForum ON;

INSERT INTO CommunityForum
    (ForumID, ForumName, Description, Status, CreatedBy, CreatedAt)
VALUES
(1,  'Boat Engine Troubleshooting',       'A forum for boat owners to ask questions and get help diagnosing engine problems such as hard starting, overheating, and unusual noises.', 'active',  1, '2026-10-01 09:00:00'),
(2,  'Outboard Engine Maintenance',       'Discuss routine outboard engine maintenance, including oil changes, spark plug replacement, fuel filter cleaning, and impeller inspections.',   'active',  1, '2026-10-02 10:30:00'),
(3,  'Inboard Engine Repairs',            'Share advice and ask questions about repairing inboard boat engines, including cooling systems, belts, exhaust systems, and engine components.', 'paused',  1, '2026-10-03 11:00:00'),
(4,  'Boat Engine Overheating Issues',    'A dedicated space for discussing boat engine overheating, restricted water flow, faulty thermostats, damaged impellers, and cooling system repairs.', 'paused',  1, '2026-10-04 08:45:00'),
(5,  'Fuel System Problems and Solutions','Discuss fuel-related engine issues, including clogged fuel filters, contaminated petrol or diesel, injector problems, and fuel pump failures.',   'closed',  1, '2026-10-05 13:15:00'),
(6,  'Engine Oil and Lubrication Advice', 'Ask questions about choosing the correct engine oil, checking oil levels, identifying oil leaks, and maintaining proper engine lubrication.',       'closed',  1, '2026-10-06 09:20:00'),
(7,  'Workshop Closure Announcements',    'NOTICE: Workshop closure announcements, holiday schedules, and important dates. Read-only for customers.',                                           'active',  1, '2026-10-07 14:00:00'),
(8,  'Engine Starting and Battery Problems','A forum for troubleshooting engines that will not start, weak batteries, faulty starter motors, electrical connections, and ignition system faults.','deleted', 1, '2026-10-08 10:00:00'),
(9,  'Boat Engine Servicing Bookings',    'Customers can ask questions about booking engine services, service intervals, estimated repair costs, and preparing their boats for scheduled maintenance.', 'active', 1, '2026-10-09 12:30:00'),
(10, 'Winter Preparation and Engine Storage','Discuss how to prepare boat engines for extended storage, including fuel stabilisation, corrosion prevention, cooling system protection, and battery maintenance.', 'active', 1, '2026-10-10 15:45:00');

SET IDENTITY_INSERT CommunityForum OFF;
GO


INSERT INTO CommunityForumMember
    (ForumID, CustomerID, JoinedAt, TermsAccepted)
VALUES
(1,  2,  '2026-10-01 09:15:00', 1),
(1,  3,  '2026-10-01 10:30:00', 1),
(2,  4,  '2026-10-02 11:00:00', 1),
(2,  5,  '2026-10-02 13:45:00', 1),
(3,  6,  '2026-10-03 08:30:00', 1),
(3,  7,  '2026-10-03 14:00:00', 1),
(4,  8,  '2026-10-04 09:00:00', 1),
(5,  9,  '2026-10-05 10:15:00', 1),
(5,  10, '2026-10-05 15:30:00', 1),
(6,  11, '2026-10-06 11:20:00', 1),
(7,  12, '2026-10-07 14:30:00', 1),
(9,  13, '2026-10-09 12:00:00', 1),
(10, 14, '2026-10-10 16:15:00', 1),
(10, 15, '2026-10-10 16:30:00', 1),
(10, 16, '2026-10-10 16:45:00', 1);
GO


INSERT INTO CommunityAnnouncement
    (ForumID, CustomerID, Content, AttachmentName, CreatedAt)
VALUES
(1,  1, 'Welcome to the Boat Engine Troubleshooting forum! Post your engine problems here, including starting difficulties, unusual noises, smoke, and loss of power.',  'Troubleshoot.jpg',            '2026-10-11 09:00:00'),
(2,  1, 'MAINTENANCE REMINDER: Regularly inspect your outboard engine oil, spark plugs, fuel filters, and cooling water outlets.',                                        'Maintanance.jpg',             '2026-10-11 10:15:00'),
(3,  1, 'INBOARD ENGINE REPAIRS: If your inboard engine is vibrating excessively or making unusual noises, stop the engine if safe and arrange an inspection.',          'Inspections.webp',            '2026-10-11 11:30:00'),
(4,  1, 'ENGINE OVERHEATING WARNING: If your boat engine temperature rises above normal, reduce the risk of damage by stopping the engine when safe.',                   'Temperature_rises.webp',      '2026-10-11 13:00:00'),
(5,  1, 'FUEL SYSTEM ADVICE: Difficulty starting your boat engine may be caused by contaminated fuel, clogged filters, or fuel delivery problems.',                      'Starting_engine_problem.png', '2026-10-12 08:45:00'),
(6,  1, 'ENGINE OIL REMINDER: Always use the oil specification recommended by your engine manufacturer.',                                                               'engine_Oil.webp',             '2026-10-12 10:00:00'),
(7,  1, 'WORKSHOP CLOSURE NOTICE: The workshop will be closed on Saturday 24 October and Sunday 25 October 2026.',                                                       'WorkshopClosure.png',         '2026-10-12 12:00:00'),
(8,  1, 'BATTERY AND STARTING ISSUES: Before requesting repairs for an engine that will not start, check for obvious battery terminal corrosion and loose connections.', 'batteryIssue.webp',           '2026-10-12 14:20:00'),
(9,  1, 'SERVICING BOOKINGS: Customers who need an engine service are encouraged to book in advance. Please provide your boat engine make and model when booking.',       'bookingInAdvance.jpg',        '2026-10-13 09:30:00'),
(10, 1, 'ENGINE STORAGE TIP: Before storing your boat for an extended period, follow the manufacturers recommended storage procedure.',                                  'boat_checkup.jpg',            '2026-10-13 11:45:00');
GO


SET IDENTITY_INSERT CommunityPost ON;

INSERT INTO CommunityPost
    (PostID, ForumID, CustomerID, Content, AttachmentName, IsPinned, CreatedAt, UpdatedAt)
VALUES
(1,  1,  2,  'My outboard engine has difficulty starting when it has been sitting overnight. What could be causing this?', NULL, 0, '2026-10-11 09:30:00', NULL),
(2,  1,  3,  'Check the spark plugs and fuel supply first. Old fuel or dirty spark plugs can cause starting problems.',    NULL, 0, '2026-10-11 10:00:00', NULL),
(3,  2,  4,  'How often should I replace the spark plugs on my outboard engine?',                                          NULL, 0, '2026-10-11 11:00:00', NULL),
(4,  2,  5,  'The replacement interval depends on the engine manufacturer and model. Check the owners manual.',             NULL, 0, '2026-10-11 11:30:00', NULL),
(5,  3,  6,  'My inboard engine has started vibrating more than usual. What should I inspect?',                             NULL, 0, '2026-10-11 12:00:00', NULL),
(6,  3,  7,  'Possible causes include worn engine mounts, shaft misalignment, or a damaged propeller.',                     NULL, 0, '2026-10-11 12:30:00', NULL),
(7,  4,  8,  'My boat engine temperature rises after about 20 minutes. The cooling water flow seems weaker than usual.',    NULL, 0, '2026-10-11 13:15:00', NULL),
(8,  4,  9,  'A blocked water intake, damaged impeller, or cooling system restriction could cause this.',                   NULL, 0, '2026-10-11 13:45:00', NULL),
(9,  5,  10, 'My engine loses power when I accelerate. Could a clogged fuel filter cause this problem?',                    NULL, 0, '2026-10-12 09:00:00', NULL),
(10, 5,  11, 'Yes, a restricted fuel filter can reduce fuel delivery and cause power loss.',                                NULL, 0, '2026-10-12 09:30:00', NULL),
(11, 6,  12, 'I noticed that my engine oil level has dropped since the previous service. What should I check?',             NULL, 0, '2026-10-12 10:30:00', NULL),
(12, 6,  13, 'Check the oil level using the procedure in your owners manual and look for signs of leaks.',                  NULL, 0, '2026-10-12 11:00:00', NULL),
(13, 7,  14, 'Thank you for the notice. Can I arrange an engine service for Friday 23 October before the closure?',         NULL, 0, '2026-10-12 12:30:00', NULL),
(14, 8,  15, 'My starter motor clicks when I turn the key, but the engine does not turn over. Could the battery be weak?',  NULL, 0, '2026-10-12 14:30:00', NULL),
(15, 8,  16, 'Yes, the battery may have enough power for the dashboard but not enough for the starter.',                    NULL, 0, '2026-10-12 15:00:00', NULL),
(16, 9,  17, 'I would like to book a routine service. What information should I provide when requesting a booking?',        NULL, 0, '2026-10-13 10:00:00', NULL),
(17, 9,  18, 'Provide the engine make, model, approximate age, last service date, and a description of any problems.',      NULL, 0, '2026-10-13 10:30:00', NULL),
(18, 10, 19, 'I plan to store my boat for several months. What steps should I take to protect the engine?',                NULL, 0, '2026-10-13 12:00:00', NULL);

SET IDENTITY_INSERT CommunityPost OFF;
GO

SET IDENTITY_INSERT CommunityReply ON;

INSERT INTO CommunityReply
    (ReplyID, PostID, CustomerID, Content, CreatedAt, UpdatedAt)
VALUES
(1,  1,  4,  'Does the engine start more easily when you pump the fuel primer before starting?',         '2026-10-11 10:15:00', NULL),
(2,  1,  2,  'I tried using the fuel primer, and it seems to help. I will also inspect the spark plugs.', '2026-10-11 10:45:00', NULL),
(3,  3,  6,  'You should also check whether the spark plugs are fouled or worn.',                         '2026-10-11 11:45:00', NULL),
(4,  5,  8,  'Does the vibration change when the boat is in neutral? That may help identify the cause.',  '2026-10-11 12:45:00', NULL),
(5,  7,  10, 'Weak cooling water flow can indicate a blocked intake or a damaged impeller.',              '2026-10-11 14:00:00', NULL),
(6,  9,  3,  'Yes, a clogged fuel filter can restrict fuel delivery. When was it last replaced?',         '2026-10-12 09:45:00', NULL),
(7,  9,  10, 'It has not been replaced for quite some time. I will arrange to have the filter inspected.','2026-10-12 10:15:00', NULL),
(8,  11, 5,  'Check for leaks around the oil filter, drain plug, and seals.',                              '2026-10-12 11:15:00', NULL),
(9,  13, 7,  'It is best to contact the workshop directly to confirm availability for Friday 23 October.','2026-10-12 13:00:00', NULL),
(10, 14, 9,  'A weak battery can still power the dashboard but fail to turn the starter motor.',          '2026-10-12 15:15:00', NULL),
(11, 14, 15, 'Thank you. I will have the battery tested and check the connections.',                       '2026-10-12 15:45:00', NULL),
(12, 16, 20, 'Remember to mention any unusual noises, overheating, or starting problems when arranging.', '2026-10-13 10:45:00', NULL),
(13, 18, 20, 'Also check the manufacturers instructions for protecting the cooling and fuel systems.',    '2026-10-13 13:00:00', NULL),
(14, 18, 19, 'Thank you for the advice. I will check the manual and prepare the engine before storing.',   '2026-10-13 13:30:00', NULL);

SET IDENTITY_INSERT CommunityReply OFF;
GO

SET IDENTITY_INSERT DirectMessage ON;

INSERT INTO DirectMessage
    (MessageID, SenderCustomerID, ReceiverCustomerID, MessageText, SentAt, IsRead, IsSystemMessage)
VALUES
(1,  2,  1, 'Good morning. I would like to enquire about diagnosing an outboard engine that struggles to start.', '2026-10-11 08:30:00', 0, 0),
(2,  3,  1, 'Hello, I need to book a routine service for my boat engine. What information do you require?',       '2026-10-11 09:15:00', 0, 0),
(3,  4,  1, 'I would like to know how much it costs to replace spark plugs and inspect the fuel filter.',         '2026-10-11 10:00:00', 0, 0),
(4,  5,  1, 'My boat engine has been overheating recently. Can I bring the boat in for an inspection?',           '2026-10-11 11:20:00', 0, 0),
(5,  6,  1, 'I have noticed unusual vibration from my inboard engine. Do you inspect engine mounts?',             '2026-10-11 13:00:00', 1, 0),
(6,  7,  1, 'Good afternoon. Should I bring my boat in or remove the engine before a scheduled service?',         '2026-10-12 08:45:00', 0, 0),
(7,  8,  1, 'I saw the workshop closure announcement. Will the workshop be open on Friday 23 October?',          '2026-10-12 09:30:00', 1, 0),
(8,  9,  1, 'My starter motor clicks when I turn the key. Can your workshop test the battery?',                   '2026-10-12 11:15:00', 0, 0),
(9,  10, 1, 'I would like to arrange an engine inspection before taking my boat out for a long trip.',            '2026-10-12 14:00:00', 0, 0),
(10, 11, 1, 'I plan to store my boat for several months. Do you provide long-term storage preparation?',         '2026-10-13 09:00:00', 0, 0),
(11, 2,  1, 'Could you also check the fuel pump during the diagnostic inspection?',                               '2026-10-13 10:30:00', 0, 0),
(12, 4,  1, 'Thank you for the maintenance advice. I would like to arrange an inspection of the cooling system.', '2026-10-13 11:45:00', 1, 0),
(13, 6,  1, 'Please let me know if I should stop using the boat until the vibration issue has been diagnosed.',   '2026-10-14 08:20:00', 0, 0),
(14, 8,  1, 'Could you please confirm your normal operating hours and whether appointments are required?',       '2026-10-14 10:00:00', 0, 0),
(15, 10, 1, 'I am following up on my service booking enquiry. Please let me know what dates are available.',      '2026-10-15 09:15:00', 0, 0);

SET IDENTITY_INSERT DirectMessage OFF;
GO