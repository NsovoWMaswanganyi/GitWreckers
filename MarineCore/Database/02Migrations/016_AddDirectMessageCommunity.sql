USE MarineCoreDB;
GO
ALTER TABLE DirectMessage
ADD IsSystemMessage BIT NOT NULL DEFAULT 0;