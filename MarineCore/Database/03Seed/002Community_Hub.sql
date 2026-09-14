USE [MarineCoreDB];
GO

CREATE TABLE dbo.CommunityForum
(
    ForumID INT IDENTITY(1,1) PRIMARY KEY,
    ForumName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'active',
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT CK_CommunityForum_Status
        CHECK (Status IN ('active','paused','closed','deleted')),

    CONSTRAINT FK_CommunityForum_CreatedBy
        FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityForumMember
(
    ForumID INT NOT NULL,
    CustomerID INT NOT NULL,
    JoinedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT PK_CommunityForumMember
        PRIMARY KEY (ForumID, CustomerID),

    CONSTRAINT FK_CommunityForumMember_Forum
        FOREIGN KEY (ForumID)
        REFERENCES dbo.CommunityForum(ForumID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityForumMember_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityPost
(
    PostID INT IDENTITY(1,1) PRIMARY KEY,
    ForumID INT NOT NULL,
    CustomerID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    AttachmentName NVARCHAR(255) NULL,
    IsPinned BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT FK_CommunityPost_Forum
        FOREIGN KEY (ForumID)
        REFERENCES dbo.CommunityForum(ForumID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityPost_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityReply
(
    ReplyID INT IDENTITY(1,1) PRIMARY KEY,
    PostID INT NOT NULL,
    CustomerID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT FK_CommunityReply_Post
        FOREIGN KEY (PostID)
        REFERENCES dbo.CommunityPost(PostID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityReply_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.CommunityAnnouncement
(
    AnnouncementID INT IDENTITY(1,1) PRIMARY KEY,
    ForumID INT NOT NULL,
    CustomerID INT NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    AttachmentName NVARCHAR(255) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2(0) NULL,

    CONSTRAINT FK_CommunityAnnouncement_Forum
        FOREIGN KEY (ForumID)
        REFERENCES dbo.CommunityForum(ForumID)
        ON DELETE CASCADE,

    CONSTRAINT FK_CommunityAnnouncement_Customer
        FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customer(customerID)
);
GO

CREATE TABLE dbo.DirectMessage
(
    MessageID INT IDENTITY(1,1) PRIMARY KEY,
    SenderCustomerID INT NOT NULL,
    ReceiverCustomerID INT NOT NULL,
    MessageText NVARCHAR(MAX) NOT NULL,
    SentAt DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    IsRead BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_DirectMessage_Sender
        FOREIGN KEY (SenderCustomerID)
        REFERENCES dbo.Customer(customerID),

    CONSTRAINT FK_DirectMessage_Receiver
        FOREIGN KEY (ReceiverCustomerID)
        REFERENCES dbo.Customer(customerID),

    CONSTRAINT CK_DirectMessage_DifferentUsers
        CHECK (SenderCustomerID <> ReceiverCustomerID)
);
GO

CREATE INDEX IX_CommunityPost_ForumID_CreatedAt
ON dbo.CommunityPost(ForumID, CreatedAt DESC);
GO

CREATE INDEX IX_CommunityReply_PostID_CreatedAt
ON dbo.CommunityReply(PostID, CreatedAt ASC);
GO

CREATE INDEX IX_DirectMessage_Conversation
ON dbo.DirectMessage
(
    SenderCustomerID,
    ReceiverCustomerID,
    SentAt
);
GO
