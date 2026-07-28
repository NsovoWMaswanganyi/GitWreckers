USE MarineCoreDB;
GO

-- =========================
-- Adding a servicePrice column in the ServiceDocket table
-- =========================
ALTER TABLE ServiceDocket
Add servicePrice DECIMAL(10,2), serviceTypePerformed VARCHAR(50);;
GO


---  ============
-- Go to the Design of Invoice and change the identity specification and have the seed as 1001 and increment by 1
---- ================
INSERT INTO Invoice VALUES
('MarineCore Auto Workshop',      'MCW-2026-001', '2026-07-01', 5000.00, 1, 750.00, 5750.00, 1, 1000, 'Cash', 5750.00),
('MarineCore Auto Workshop', 'MCW-2026-005', '2026-07-10', 2700.00, 0,  405.00, 3105.00, 5, 1004, NULL, 0.00),
('MarineCore Auto Workshop',      'MCW-2026-006', '2026-07-12', 5000.00, 1, 750.00, 5750.00, 3, 1005, 'Debit Card',  5750.00);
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

-- =========================
-- Rename problemSolvable column
-- =========================
EXEC sp_rename 'ServiceDocket.problemSolvable', 'problemSolved', 'COLUMN';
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