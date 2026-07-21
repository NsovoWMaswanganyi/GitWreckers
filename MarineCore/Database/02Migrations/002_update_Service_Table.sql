USE MarineCoreDB;
GO

-- =========================
-- Adding a dateLastUpdated column in the Service table in order to keep track of when the update of a service status last occured
-- =========================
ALTER TABLE Service
Add dateLastUpdated datetime2(0);
GO
