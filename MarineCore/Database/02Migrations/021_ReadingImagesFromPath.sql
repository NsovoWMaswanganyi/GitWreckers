USE MarineCoreDB;
GO
ALTER TABLE Engine
ADD enginePictureFileName NVARCHAR(255) NULL;
ALTER TABLE Part
ADD partPictureFileName NVARCHAR(255) NULL;

GO

UPDATE Engine SET enginePictureFileName= 'engine_picture.png';


UPDATE Part SET partPictureFileName ='Check_Valve.jpg' WHERE partID=200001;
UPDATE Part SET partPictureFileName ='Clutch_Dog.jpg' WHERE partID=200002;
UPDATE Part SET partPictureFileName ='con_rod_bearing.jpg' WHERE partID=200003;
UPDATE Part SET partPictureFileName ='Connecting_Rod_Kit.png' WHERE partID=200004;
UPDATE Part SET partPictureFileName ='Crank_Shaft.jpg' WHERE partID=200005;
UPDATE Part SET partPictureFileName ='Cyl_Head_Gasket.png' WHERE partID=200006;
UPDATE Part SET partPictureFileName ='Cylinder_liner.webp' WHERE partID=200007;
UPDATE Part SET partPictureFileName ='Cylider.jpg' WHERE partID=200008;
UPDATE Part SET partPictureFileName ='Engine_Camshaft.png' WHERE partID=200009;
UPDATE Part SET partPictureFileName ='Fuel_Filter.jpg' WHERE partID=200010;
UPDATE Part SET partPictureFileName ='Fuel_Pump_Assy.jpg' WHERE partID=200011;
UPDATE Part SET partPictureFileName ='Gasket_Kit.jpg' WHERE partID=200012;
UPDATE Part SET partPictureFileName ='Gear.jpg' WHERE partID=200013;
UPDATE Part SET partPictureFileName ='Ignition_Coil.jpg' WHERE partID=200014;
UPDATE Part SET partPictureFileName ='Impeller.jpg' WHERE partID=200015;
UPDATE Part SET partPictureFileName ='Inner_Cover_Exhaust.jpg' WHERE partID=200016;
UPDATE Part SET partPictureFileName ='Needle_Bearing.jpg' WHERE partID=200017;
UPDATE Part SET partPictureFileName ='Nozzle.jpg' WHERE partID=200018;
UPDATE Part SET partPictureFileName ='Oil_seal.jpg' WHERE partID=200019;
UPDATE Part SET partPictureFileName ='Piston_Pin_Clips.jpg' WHERE partID=200020;
UPDATE Part SET partPictureFileName ='piston_ringset.jpg' WHERE partID=200021;
UPDATE Part SET partPictureFileName ='Reed_valve.jpg' WHERE partID=200022;
UPDATE Part SET partPictureFileName ='Skeg.jpeg' WHERE partID=200023;
UPDATE Part SET partPictureFileName ='Solenoid.jpg' WHERE partID=200024;

GO

ALTER TABLE Engine
DROP COLUMN pictureOfEngine;

ALTER TABLE Part
DROP COLUMN pictureOfPart;
