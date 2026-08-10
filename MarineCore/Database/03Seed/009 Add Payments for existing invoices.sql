USE MarineCoreDB_Aziswa;
GO

CREATE TABLE Payment (
    paymentID INT IDENTITY(300001,1) PRIMARY KEY,
    invoiceID INT NOT NULL,
    method VARCHAR(50) NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    date DATE NOT NULL,
    FOREIGN KEY (invoiceID) REFERENCES Invoice(invoiceID)
);
GO

-- INSERT PAYMENT DATA FOR EXISTING INVOICES

-- Invoice 1001 (Paid)
INSERT INTO Payment (invoiceID, method, amount, date)
SELECT 1001, 'Cash', totalAmount, GETDATE()
FROM Invoice WHERE invoiceID = 1001 AND isPayed = 1;

-- Invoice 1003 (Paid)
INSERT INTO Payment (invoiceID, method, amount, date)
SELECT 1003, 'Debit Card', totalAmount, GETDATE()
FROM Invoice WHERE invoiceID = 1003 AND isPayed = 1;

-- Any other paid invoices
INSERT INTO Payment (invoiceID, method, amount, date)
SELECT invoiceID, 
       CASE 
           WHEN method IS NULL THEN 'Cash' 
           ELSE method 
       END,
       totalAmount, 
       GETDATE()
FROM Invoice 
WHERE isPayed = 1 
  AND invoiceID NOT IN (SELECT invoiceID FROM Payment);
GO
