USE MarineCoreDB;
GO

INSERT INTO Engine (engineSerialNo, modelNo, yearOfManufacture, horsePower, fuelType, notes, customerID, pictureOfEngine)
VALUES
('7X8Y9Z-001', 'MDL-A1', 2018, 150, 'Petrol', 'Reliable 4-stroke petrol engine, ideal for leisure and light commercial use', 7, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\engine_picture.png', SINGLE_BLOB) AS engine_picture)),
('8A1B2C-002', 'MDL-B2', 2020, 220, 'Diesel', 'Heavy-duty diesel engine with excellent torque for marine applications', 8, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\engine_picture.png', SINGLE_BLOB) AS engine_picture)),
('9D3E4F-003', 'MDL-C3', 2019, 180, 'Hybrid', 'Advanced hybrid powertrain offering fuel efficiency and reduced emissions', 9, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\engine_picture.png', SINGLE_BLOB) AS engine_picture)),
('0G5H6I-004', 'MDL-D4', 2021, 300, 'Petrol', 'High-performance petrol engine designed for speed and reliability', 10, (SELECT * FROM OPENROWSET(BULK 'C:\Engine_Parts\engine_picture.png', SINGLE_BLOB) AS engine_picture));
GO