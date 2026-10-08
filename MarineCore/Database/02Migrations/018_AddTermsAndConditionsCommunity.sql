USE MarineCoreDB;
GO
ALTER TABLE CommunityForumMember
ADD TermsAccepted BIT NOT NULL DEFAULT 0;
