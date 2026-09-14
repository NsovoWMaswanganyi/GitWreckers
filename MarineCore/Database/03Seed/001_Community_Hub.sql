USE MarineCoreDB;
GO

CREATE TABLE ForumPosts (
    PostID INT PRIMARY KEY IDENTITY(1,1),
    customerUserID INT FOREIGN KEY REFERENCES Customer(customerID),
    Title NVARCHAR(200) NOT NULL,
    Body NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE DirectMessages (
    MessageID INT PRIMARY KEY IDENTITY(1,1),
    SenderID INT FOREIGN KEY REFERENCES Customer(customerID),
    ReceiverID INT FOREIGN KEY REFERENCES Customer(customerID),
    MessageText NVARCHAR(MAX) NOT NULL,
    SentAt DATETIME DEFAULT GETDATE()
);

-- Stored Procedure to Fetch Posts with Customer Names
CREATE PROCEDURE sp_GetForumPosts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.PostID,
        p.Title,
        p.Body,
        p.CreatedAt,
        c.emailAddress AS [Username] -- Adjust CustomerName to match your column (e.g., FullName, Username)
    FROM ForumPosts p
    INNER JOIN Customer c ON p.customerUserID = c.customerID
    ORDER BY p.CreatedAt DESC;
END;
GO

-- Stored Procedure to Insert Posts
CREATE PROCEDURE sp_AddForumPost
    @customerUserID INT,
    @Title NVARCHAR(200),
    @Body NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ForumPosts (customerUserID, Title, Body)
    VALUES (@customerUserID, @Title, @Body);
END;
GO