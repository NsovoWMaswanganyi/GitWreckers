USE MarineCoreDB;
GO
ALTER TABLE DirectMessage
ADD IsSystemMessage BIT NOT NULL DEFAULT 0;

DROP TABLE Users;

ALTER TABLE CommunityAnnouncement DROP COLUMN UpdatedAt;