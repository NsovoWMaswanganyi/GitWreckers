--  ======================
-- DO THIS BEFORE RUNNING THIS

-- 1. Run the 001_update_ServiceDocket_Table file in the migration folder

-- 2. In Object Explorer, expand your database → expand Tables.
-- 3. Right‑click the table you want to modify → choose Design. [The tables are Service, ServiceDocket, ServiceNote, ServiceRequest, Part. Do each one by one]
-- 4. In the design grid, click on the column you want to set as identity (usually a primary key like ID). [e.g for the Service table it'll be the serviceID]
-- 5. In the Column Properties pane (bottom of the window):
-- 6.Find Identity Specification. Expand it.
-- 7. Set (Is Identity) to Yes.
-- 8. Set Identity Increment (default is 1). [Leave it as 1]
-- 9. Set Identity Seed (default is 1). [For Service, make it 1000] [For ServiceDocket, make it 100] [For ServiceNote, leave it as 1] [For ServiceRequest, make it 1000] [For Part, make it 200001]
-- 10. Save the changes (Ctrl+S or click the save icon).
-- 11. There is an image in the assets folder which is called engine_picture.png and a folder called Engine_Parts, move them to the root of your C drive [C:\engine_picture.png] [C:\Engine_Parts\...]
--12. Now you can run it

USE MarineCoreDB;
GO

INSERT INTO Customer VALUES ('Liam', 'Johnson', 'liamjohnson@gmail.com', '+27 82 345 6789', '45 Ocean View Drive, Summerstrand, Port Elizabeth, South Africa'),
('Sophia', 'Miller', 'sophiamiller@yahoo.com', '+27 83 987 6543', '12 Greenfields Avenue, Rondebosch, Cape Town, South Africa'),
('Noah', 'Smith', 'noah2smith@gmail.com', '+27 81 234 5670', '89 Maple Street, Hatfield, Pretoria, South Africa'),
('Emma', 'Brown', 'emmabrown@yahoo.com', '+27 84 765 4321', '77 Rosebank Road, Sandton, Johannesburg, South Africa'),
('Ethan', 'Williams', 'ethan1williams@gmail.com', '+27 82 111 2233', '21 Blue Lagoon Street, Durban North, Durban, South Africa'),
('Ava', 'Taylor', 'avataylor@gmail.com', '+27 83 555 6677', '10 Olive Grove, Stellenbosch, Western Cape, South Africa');
GO


INSERT INTO Engine VALUES
('0T123456', 'MDL-A1', 2018, 150, 'Petrol', 'Compact engine, reliable for small cars', 1,(SELECT * FROM openrowset(bulk 'C:\engine_picture.png', single_blob) as engine_picture)),
('6G4-X-1005452', 'MDL-B2', 2020, 220, 'Diesel', 'High torque, suitable for trucks', 2,(SELECT * FROM openrowset(bulk 'C:\engine_picture.png', single_blob) as engine_picture)),
('1A234567', 'MDL-C3', 2019, 180, 'Hybrid', 'Fuel efficient, eco-friendly design', 3,(SELECT * FROM openrowset(bulk 'C:\engine_picture.png', single_blob) as engine_picture)),
('0F765432', 'MDL-D4', 2021, 300, 'Petrol', 'Performance engine for sports cars', 4,(SELECT * FROM openrowset(bulk 'C:\engine_picture.png', single_blob) as engine_picture)),
('6H5-Y-2006789', 'MDL-E5', 2017, 120, 'Diesel', 'Durable engine, used in utility vehicles', 5,(SELECT * FROM openrowset(bulk 'C:\engine_picture.png', single_blob) as engine_picture)),
('0R987654', 'MDL-F6', 2022, 200, 'Electric', 'Zero emissions, advanced battery system', 3,(SELECT * FROM openrowset(bulk 'C:\engine_picture.png', single_blob) as engine_picture));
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
('Check Valve', 395.00, 150.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Check_Valve.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Clutch Dog', 1390.00, 540.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Clutch_Dog.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Connecting Rod Bearing', 390.00, 160.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\con_rod_bearing.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Connecting Rod Kit', 1590.00, 610.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Connecting_Rod_Kit.png', SINGLE_BLOB) AS Engine_Part_Picture)),
('Crank Shaft', 7500.00, 2700.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Crank_Shaft.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Cylinder Head Gasket', 563.42, 223.42, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Cyl_Head_Gasket.png', SINGLE_BLOB) AS Engine_Part_Picture)),
('Cylinder Liner', 1050.00, 430.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Cylinder liner.webp', SINGLE_BLOB) AS Engine_Part_Picture)),
('Cylinder', 10500.00, 3700.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Cylider.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Engine Camshaft', 0.00, 0.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Engine_Camshaft.png', SINGLE_BLOB) AS Engine_Part_Picture)),
('Fuel Filter', 295.00, 120.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Fuel_Filter.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Fuel Pump Assembly', 1350.00, 520.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Fuel_Pump_Assy.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Gasket Kit', 1850.00, 700.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Gasket_Kit.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Gear Set', 4950.00, 1850.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Gear.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Ignition Coil', 555.00, 210.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Ignition_Coil.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Impeller', 200.00, 90.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Impeller.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Inner Cover, Exhaust', 1480.00, 530.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Inner_Cover_Exhaust.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Needle Bearing', 180.00, 85.00, 0, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Needle_Bearing.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Nozzle', 145.00, 70.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Nozzle.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Oil Seal', 195.00, 105.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Oil_seal.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Piston Pin Clips', 35.00, 25.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Piston_Pin_Clips.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Piston Ring Set', 450.00, 185.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\piston_ringset.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Reed Valve', 320.00, 130.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Reed_valve.jpg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Skeg', 950.00, 400.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Skeg.jpeg', SINGLE_BLOB) AS Engine_Part_Picture)),
('Solenoid', 540.00, 220.00, 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\Solenoid.jpg', SINGLE_BLOB) AS Engine_Part_Picture));
GO

-- INSERT INTO Part VALUES ('Battery',2400.00, 2800.00,10,);
-- GO


INSERT INTO PartUsed VALUES 
(100,200029,1), (100, 200022, 1), (100, 200015,1), (102, 200013,1), (102, 200014, 1), (102, 200030,1), (102, 200031,1) , (103, 200026,1),
(104, 200016, 1), (104, 200025,1);
GO
