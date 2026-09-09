USE MarineCoreDB;
GO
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
