USE MarineCoreDB;
GO

UPDATE Part
SET markupPercentage = ROUND(unitCost * (CASE
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 <  7.5 THEN 0.05
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 < 12.5 THEN 0.10
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 < 17.5 THEN 0.15
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 < 22.5 THEN 0.20
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 < 27.5 THEN 0.25
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 < 32.5 THEN 0.30
    WHEN markupPercentage / NULLIF(unitCost, 0) * 100 < 52.5 THEN 0.50
    ELSE 0.55
END), 2)
WHERE unitCost > 0 AND markupPercentage IS NOT NULL;
GO