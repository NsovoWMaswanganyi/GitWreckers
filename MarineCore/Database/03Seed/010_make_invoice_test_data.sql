USE MarineCoreDB;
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
