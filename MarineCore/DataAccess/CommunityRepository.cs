using MarineCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MarineCore.DataAccess
{
    public class CommunityRepository
    {
        // =========================================================
        // GET ALL FORUMS
        // =========================================================

        public List<Forum> GetForums(int customerID,bool isOwner)
        {
            List<Forum> forums = new List<Forum>();

            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT
                        f.ForumID,
                        f.ForumName,
                        f.Description,
                        f.Status,
                        f.CreatedBy,
                        LTRIM(RTRIM(
                            ISNULL(c.customerFname, '') +
                            ' ' +
                            ISNULL(c.customerLname, '')
                        )) AS CreatedByName,
                        f.CreatedAt,

                        (
                            SELECT COUNT(*)
                            FROM CommunityForumMember fm
                            WHERE fm.ForumID = f.ForumID
                        ) AS MemberCount,

                        (
                            SELECT COUNT(*)
                            FROM CommunityPost p
                            WHERE p.ForumID = f.ForumID
                        ) AS PostCount,

                        (
                            SELECT COUNT(*)
                            FROM CommunityAnnouncement a
                            WHERE a.ForumID = f.ForumID
                        ) AS AnnouncementCount,

                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1
                                FROM CommunityForumMember fm2
                                WHERE fm2.ForumID = f.ForumID
                                  AND fm2.CustomerID = @CustomerID
                            )
                            THEN CAST(1 AS BIT)
                            ELSE CAST(0 AS BIT)
                        END AS IsMember

                    FROM CommunityForum f

                    INNER JOIN Customer c
                        ON c.customerID = f.CreatedBy

                    WHERE f.Status <> 'deleted' AND f.Status <> 'closed'

                    ORDER BY f.CreatedAt DESC;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value = customerID;

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Forum forum = new Forum();

                            forum.ForumID =
                                Convert.ToInt32(
                                    reader["ForumID"]);

                            forum.ForumName =
                                Convert.ToString(
                                    reader["ForumName"]);

                            forum.Description =
                                Convert.ToString(
                                    reader["Description"]);

                            forum.Status =
                                Convert.ToString(
                                    reader["Status"]);

                            forum.CreatedBy =
                                Convert.ToInt32(
                                    reader["CreatedBy"]);

                            forum.CreatedByName =
                                Convert.ToString(
                                    reader["CreatedByName"]);

                            forum.CreatedAt =
                                Convert.ToDateTime(
                                    reader["CreatedAt"]);

                            forum.MemberCount =
                                Convert.ToInt32(
                                    reader["MemberCount"]);

                            forum.PostCount =
                                Convert.ToInt32(
                                    reader["PostCount"]);

                            forum.AnnouncementCount =
                                Convert.ToInt32(
                                    reader["AnnouncementCount"]);

                            forum.IsMember =
                                Convert.ToBoolean(
                                    reader["IsMember"]);

                            forums.Add(forum);
                        }
                    }
                }
            }

            return forums;
        }


        // =========================================================
        // GET ONE FORUM
        // =========================================================

        public Forum GetForum(
            int forumID,
            int customerID,
            bool isOwner)
        {
            Forum forum = null;

            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT
                        f.ForumID,
                        f.ForumName,
                        f.Description,
                        f.Status,
                        f.CreatedBy,
                        LTRIM(RTRIM(
                            ISNULL(c.customerFname, '') +
                            ' ' +
                            ISNULL(c.customerLname, '')
                        )) AS CreatedByName,
                        f.CreatedAt,

                        (
                            SELECT COUNT(*)
                            FROM CommunityForumMember fm
                            WHERE fm.ForumID = f.ForumID
                        ) AS MemberCount,

                        (
                            SELECT COUNT(*)
                            FROM CommunityPost p
                            WHERE p.ForumID = f.ForumID
                        ) AS PostCount,

                        CASE
                            WHEN EXISTS
                            (
                                SELECT 1
                                FROM CommunityForumMember fm2
                                WHERE fm2.ForumID = f.ForumID
                                  AND fm2.CustomerID = @CustomerID
                            )
                            THEN CAST(1 AS BIT)
                            ELSE CAST(0 AS BIT)
                        END AS IsMember

                    FROM CommunityForum f

                    INNER JOIN Customer c
                        ON c.customerID = f.CreatedBy

                    WHERE f.ForumID = @ForumID
  AND f.Status <> 'deleted'
  AND (
        @IsOwner = 1
        OR f.Status <> 'closed'
      );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value = forumID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value = customerID;

                    command.Parameters.Add(
    "@IsOwner",
    SqlDbType.Bit).Value = isOwner;
                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            forum = new Forum();

                            forum.ForumID =
                                Convert.ToInt32(
                                    reader["ForumID"]);

                            forum.ForumName =
                                Convert.ToString(
                                    reader["ForumName"]);

                            forum.Description =
                                Convert.ToString(
                                    reader["Description"]);

                            forum.Status =
                                Convert.ToString(
                                    reader["Status"]);

                            forum.CreatedBy =
                                Convert.ToInt32(
                                    reader["CreatedBy"]);

                            forum.CreatedByName =
                                Convert.ToString(
                                    reader["CreatedByName"]);

                            forum.CreatedAt =
                                Convert.ToDateTime(
                                    reader["CreatedAt"]);

                            forum.MemberCount =
                                Convert.ToInt32(
                                    reader["MemberCount"]);

                            forum.PostCount =
                                Convert.ToInt32(
                                    reader["PostCount"]);

                            forum.IsMember =
                                Convert.ToBoolean(
                                    reader["IsMember"]);
                        }
                    }
                }
            }

            return forum;
        }


        // =========================================================
        // CREATE FORUM
        // =========================================================

        public int CreateForum(
            string name,
            string description,
            int customerID)
        {
            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    INSERT INTO CommunityForum
                    (
                        ForumName,
                        Description,
                        Status,
                        CreatedBy
                    )

                    OUTPUT INSERTED.ForumID

                    VALUES
                    (
                        @ForumName,
                        @Description,
                        'active',
                        @CreatedBy
                    );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumName",
                        SqlDbType.NVarChar, 150).Value =
                        name;

                    command.Parameters.Add(
                        "@Description",
                        SqlDbType.NVarChar, 1000).Value =
                        string.IsNullOrWhiteSpace(description)
                            ? (object)DBNull.Value
                            : description;

                    command.Parameters.Add(
                        "@CreatedBy",
                        SqlDbType.Int).Value =
                        customerID;

                    connection.Open();

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }


        // =========================================================
        // UPDATE FORUM
        // =========================================================

        public void UpdateForum(
            int forumID,
            string name,
            string description)
        {
            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    UPDATE CommunityForum

                    SET
                        ForumName = @ForumName,
                        Description = @Description

                    WHERE ForumID = @ForumID;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumName",
                        SqlDbType.NVarChar, 150).Value =
                        name;

                    command.Parameters.Add(
                        "@Description",
                        SqlDbType.NVarChar, 1000).Value =
                        string.IsNullOrWhiteSpace(description)
                            ? (object)DBNull.Value
                            : description;

                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // CHANGE FORUM STATUS
        // =========================================================

        public void ChangeForumStatus(
            int forumID,
            string status)
        {
            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    UPDATE CommunityForum

                    SET Status = @Status

                    WHERE ForumID = @ForumID;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@Status",
                        SqlDbType.VarChar, 20).Value =
                        status;

                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // JOIN FORUM
        // =========================================================

        public void JoinForum(
            int forumID,
            int customerID)
        {
            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    IF NOT EXISTS
                    (
                        SELECT 1
                        FROM CommunityForumMember
                        WHERE ForumID = @ForumID
                          AND CustomerID = @CustomerID
                    )

                    BEGIN

                        INSERT INTO CommunityForumMember
                        (
                            ForumID,
                            CustomerID
                        )

                        SELECT
                            @ForumID,
                            @CustomerID

                        WHERE EXISTS
                        (
                            SELECT 1
                            FROM CommunityForum
                            WHERE ForumID = @ForumID
                              AND Status = 'active'
                        );

                    END;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        customerID;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // LEAVE FORUM
        // =========================================================

        public void LeaveForum(
            int forumID,
            int customerID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    DELETE FROM CommunityForumMember

                    WHERE ForumID = @ForumID
                      AND CustomerID = @CustomerID;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        customerID;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // GET POSTS
        // =========================================================

        public List<ForumPost> GetPosts(
            int forumID)
        {
            List<ForumPost> posts =
                new List<ForumPost>();

            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    SELECT
                        p.PostID,
                        p.ForumID,
                        p.CustomerID,

                        LTRIM(RTRIM(
                            ISNULL(c.customerFname, '') +
                            ' ' +
                            ISNULL(c.customerLname, '')
                        )) AS AuthorName,

                        ISNULL(
                            c.UserRole,
                            'Customer'
                        ) AS AuthorRole,

                        p.Content,
                        p.AttachmentName,
                        p.IsPinned,
                        p.CreatedAt,
                        p.UpdatedAt

                    FROM CommunityPost p

                    INNER JOIN Customer c
                        ON c.customerID = p.CustomerID

                    WHERE p.ForumID = @ForumID

                    ORDER BY
                        p.IsPinned DESC,
                        p.CreatedAt DESC;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ForumPost post =
                                new ForumPost();

                            post.PostID =
                                Convert.ToInt32(
                                    reader["PostID"]);

                            post.ForumID =
                                Convert.ToInt32(
                                    reader["ForumID"]);

                            post.CustomerID =
                                Convert.ToInt32(
                                    reader["CustomerID"]);

                            post.AuthorName =
                                Convert.ToString(
                                    reader["AuthorName"]);

                            post.AuthorRole =
                                Convert.ToString(
                                    reader["AuthorRole"]);

                            post.Content =
                                Convert.ToString(
                                    reader["Content"]);

                            post.AttachmentName =
                                reader["AttachmentName"] ==
                                DBNull.Value
                                    ? null
                                    : Convert.ToString(
                                        reader["AttachmentName"]);

                            post.IsPinned =
                                Convert.ToBoolean(
                                    reader["IsPinned"]);

                            post.CreatedAt =
                                Convert.ToDateTime(
                                    reader["CreatedAt"]);

                            if (reader["UpdatedAt"] !=
                                DBNull.Value)
                            {
                                post.UpdatedAt =
                                    Convert.ToDateTime(
                                        reader["UpdatedAt"]);
                            }

                            posts.Add(post);
                        }
                    }
                }
            }

            return posts;
        }


        // =========================================================
        // GET REPLIES
        // =========================================================

        public List<ForumReply> GetReplies(
            int postID)
        {
            List<ForumReply> replies =
                new List<ForumReply>();

            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    SELECT
                        r.ReplyID,
                        r.PostID,
                        r.CustomerID,

                        LTRIM(RTRIM(
                            ISNULL(c.customerFname, '') +
                            ' ' +
                            ISNULL(c.customerLname, '')
                        )) AS AuthorName,

                        ISNULL(
                            c.UserRole,
                            'Customer'
                        ) AS AuthorRole,

                        r.Content,
                        r.CreatedAt,
                        r.UpdatedAt

                    FROM CommunityReply r

                    INNER JOIN Customer c
                        ON c.customerID = r.CustomerID

                    WHERE r.PostID = @PostID

                    ORDER BY r.CreatedAt ASC;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@PostID",
                        SqlDbType.Int).Value =
                        postID;

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ForumReply reply =
                                new ForumReply();

                            reply.ReplyID =
                                Convert.ToInt32(
                                    reader["ReplyID"]);

                            reply.PostID =
                                Convert.ToInt32(
                                    reader["PostID"]);

                            reply.CustomerID =
                                Convert.ToInt32(
                                    reader["CustomerID"]);

                            reply.AuthorName =
                                Convert.ToString(
                                    reader["AuthorName"]);

                            reply.AuthorRole =
                                Convert.ToString(
                                    reader["AuthorRole"]);

                            reply.Content =
                                Convert.ToString(
                                    reader["Content"]);

                            reply.CreatedAt =
                                Convert.ToDateTime(
                                    reader["CreatedAt"]);

                            if (reader["UpdatedAt"] !=
                                DBNull.Value)
                            {
                                reply.UpdatedAt =
                                    Convert.ToDateTime(
                                        reader["UpdatedAt"]);
                            }

                            replies.Add(reply);
                        }
                    }
                }
            }

            return replies;
        }


        // =========================================================
        // ADD POST
        // =========================================================

        public int AddPost(
            int forumID,
            int customerID,
            string content,
            string attachmentName)
        {
            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    INSERT INTO CommunityPost
                    (
                        ForumID,
                        CustomerID,
                        Content,
                        AttachmentName
                    )

                    OUTPUT INSERTED.PostID

                    SELECT
                        @ForumID,
                        @CustomerID,
                        @Content,
                        @AttachmentName

                    WHERE EXISTS
                    (
                        SELECT 1
                        FROM CommunityForumMember
                        WHERE ForumID = @ForumID
                          AND CustomerID = @CustomerID
                    )

                    AND EXISTS
                    (
                        SELECT 1
                        FROM CommunityForum
                        WHERE ForumID = @ForumID
                          AND Status = 'active'
                    );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        customerID;

                    command.Parameters.Add(
                        "@Content",
                        SqlDbType.NVarChar).Value =
                        content;

                    command.Parameters.Add(
                        "@AttachmentName",
                        SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(
                            attachmentName)
                            ? (object)DBNull.Value
                            : attachmentName;

                    connection.Open();

                    object result =
                        command.ExecuteScalar();

                    if (result == null)
                    {
                        return 0;//You must join an active forum before posting.
                       
                    }

                    return Convert.ToInt32(result);
                }
            }
        }


        // =========================================================
        // ADD REPLY
        // =========================================================

        public int AddReply(
    int postID,
    int customerID,
    bool isOwner,
    string content)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            INSERT INTO CommunityReply
            (
                PostID,
                CustomerID,
                Content
            )

            OUTPUT INSERTED.ReplyID

            SELECT
                @PostID,
                @CustomerID,
                @Content

            WHERE EXISTS
            (
                SELECT 1
                FROM CommunityPost p
                INNER JOIN CommunityForum f
                    ON f.ForumID = p.ForumID

                WHERE p.PostID = @PostID
                  AND
                  (
                      @IsOwner = 1
                      OR f.Status = 'active'
                  )
                  AND
                  (
                      @IsOwner = 1
                      OR EXISTS
                      (
                          SELECT 1
                          FROM CommunityForumMember fm
                          WHERE fm.ForumID = f.ForumID
                            AND fm.CustomerID = @CustomerID
                      )
                  )
            );
        ";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@PostID",
                        SqlDbType.Int).Value = postID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value = customerID;

                    command.Parameters.Add(
                        "@IsOwner",
                        SqlDbType.Bit).Value = isOwner;

                    command.Parameters.Add(
                        "@Content",
                        SqlDbType.NVarChar).Value = content;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        return 0;
                    }

                    return Convert.ToInt32(result);
                }
            }
        }


        // =========================================================
        // UPDATE POST
        // =========================================================

        public void UpdatePost(
            int postID,
            int customerID,
            bool isOwner,
            string content)
        {
            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    UPDATE CommunityPost

                    SET
                        Content = @Content,
                        UpdatedAt = SYSDATETIME()

                    WHERE PostID = @PostID

                    AND
                    (
                        CustomerID = @CustomerID
                        OR @IsOwner = 1
                    );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@Content",
                        SqlDbType.NVarChar).Value =
                        content;

                    command.Parameters.Add(
                        "@PostID",
                        SqlDbType.Int).Value =
                        postID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        customerID;

                    command.Parameters.Add(
                        "@IsOwner",
                        SqlDbType.Bit).Value =
                        isOwner;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // DELETE POST
        // =========================================================

        public void DeletePost(
    int postID,
    int customerID,
    bool isOwner)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            DELETE FROM CommunityPost
            WHERE PostID = @PostID
              AND
              (
                  CustomerID = @CustomerID
                  OR @IsOwner = 1
              )
              AND EXISTS
              (
                  SELECT 1
                  FROM CommunityForum f
                  WHERE f.ForumID = CommunityPost.ForumID
                    AND f.Status = 'active'
              );
        ";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@PostID", SqlDbType.Int).Value = postID;
                    command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;
                    command.Parameters.Add("@IsOwner", SqlDbType.Bit).Value = isOwner;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // DELETE REPLY
        // =========================================================

        public void DeleteReply(
    int replyID,
    int customerID,
    bool isOwner)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            DELETE FROM CommunityReply
            WHERE ReplyID = @ReplyID
              AND
              (
                  CustomerID = @CustomerID
                  OR @IsOwner = 1
              )
              AND EXISTS
              (
                  SELECT 1
                  FROM CommunityPost p
                  INNER JOIN CommunityForum f
                      ON f.ForumID = p.ForumID
                  WHERE p.PostID = CommunityReply.PostID
                    AND f.Status = 'active'
              );
        ";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@ReplyID", SqlDbType.Int).Value = replyID;
                    command.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerID;
                    command.Parameters.Add("@IsOwner", SqlDbType.Bit).Value = isOwner;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // PIN / UNPIN
        // =========================================================

        public void TogglePin(int postID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            UPDATE CommunityPost
            SET IsPinned =
                CASE
                    WHEN IsPinned = 1 THEN 0
                    ELSE 1
                END
            WHERE PostID = @PostID
              AND EXISTS
              (
                  SELECT 1
                  FROM CommunityForum f
                  WHERE f.ForumID = CommunityPost.ForumID
                    AND f.Status = 'active'
              );
        ";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@PostID", SqlDbType.Int).Value = postID;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // GET ANNOUNCEMENTS
        // =========================================================

        public List<ForumAnnouncement> GetAnnouncements(
            int forumID)
        {
            List<ForumAnnouncement> announcements =
                new List<ForumAnnouncement>();

            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
                    SELECT
                        a.AnnouncementID,
                        a.ForumID,
                        a.CustomerID,

                        LTRIM(RTRIM(
                            ISNULL(c.customerFname, '') +
                            ' ' +
                            ISNULL(c.customerLname, '')
                        )) AS AuthorName,

                        ISNULL(
                            c.UserRole,
                            'Customer'
                        ) AS AuthorRole,

                        a.Content,
                        a.AttachmentName,
                        a.CreatedAt

                    FROM CommunityAnnouncement a

                    INNER JOIN Customer c
                        ON c.customerID = a.CustomerID

                    WHERE a.ForumID = @ForumID

                    ORDER BY a.CreatedAt DESC;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ForumAnnouncement announcement =
                                new ForumAnnouncement();

                            announcement.AnnouncementID =
                                Convert.ToInt32(
                                    reader["AnnouncementID"]);

                            announcement.ForumID =
                                Convert.ToInt32(
                                    reader["ForumID"]);

                            announcement.CustomerID =
                                Convert.ToInt32(
                                    reader["CustomerID"]);

                            announcement.AuthorName =
                                Convert.ToString(
                                    reader["AuthorName"]);

                            announcement.AuthorRole =
                                Convert.ToString(
                                    reader["AuthorRole"]);

                            announcement.Content =
                                Convert.ToString(
                                    reader["Content"]);

                            announcement.AttachmentName =
                                reader["AttachmentName"] ==
                                DBNull.Value
                                    ? null
                                    : Convert.ToString(
                                        reader["AttachmentName"]);

                            announcement.CreatedAt =
                                Convert.ToDateTime(
                                    reader["CreatedAt"]);

                            announcements.Add(
                                announcement);
                        }
                    }
                }
            }

            return announcements;
        }


        // =========================================================
        // ADD ANNOUNCEMENT
        // =========================================================

        public int AddAnnouncement(int forumID,int customerID,
            string content,string attachmentName)
        {
            using (SqlConnection connection =DbHelper.GetConnection())
            {
                string sql = @"
                    INSERT INTO CommunityAnnouncement
                    (
                        ForumID,
                        CustomerID,
                        Content,
                        AttachmentName
                    )

                    OUTPUT INSERTED.AnnouncementID

                    VALUES
                    (
                        @ForumID,
                        @CustomerID,
                        @Content,
                        @AttachmentName
                    );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@ForumID",
                        SqlDbType.Int).Value =
                        forumID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        customerID;

                    command.Parameters.Add(
                        "@Content",
                        SqlDbType.NVarChar).Value =
                        content;

                    command.Parameters.Add(
                        "@AttachmentName",
                        SqlDbType.NVarChar, 255).Value =
                        string.IsNullOrWhiteSpace(
                            attachmentName)
                            ? (object)DBNull.Value
                            : attachmentName;

                    connection.Open();

                    return Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }


        // =========================================================
        // DELETE ANNOUNCEMENT
        // =========================================================

        public void DeleteAnnouncement(
            int announcementID,
            int customerID,
            bool isOwner)
        {
            using (SqlConnection connection =
                   DbHelper.GetConnection())
            {
                string sql = @"
                    DELETE FROM CommunityAnnouncement

                    WHERE AnnouncementID =
                          @AnnouncementID

                    AND
                    (
                        CustomerID = @CustomerID
                        OR @IsOwner = 1
                    );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@AnnouncementID",
                        SqlDbType.Int).Value =
                        announcementID;

                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        customerID;

                    command.Parameters.Add(
                        "@IsOwner",
                        SqlDbType.Bit).Value =
                        isOwner;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }
        public List<Forum> GetAllForumsForAdmin()
        {
            List<Forum> forums = new List<Forum>();

            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            SELECT
                f.ForumID,
                f.ForumName,
                f.Description,
                f.Status,
                f.CreatedBy,
                LTRIM(RTRIM(
                    ISNULL(c.customerFname, '') +
                    ' ' +
                    ISNULL(c.customerLname, '')
                )) AS CreatedByName,
                f.CreatedAt,

                (SELECT COUNT(*) FROM CommunityForumMember fm
                 WHERE fm.ForumID = f.ForumID) AS MemberCount,

                (SELECT COUNT(*) FROM CommunityPost p
                 WHERE p.ForumID = f.ForumID) AS PostCount,

                (SELECT COUNT(*) FROM CommunityAnnouncement a
                 WHERE a.ForumID = f.ForumID) AS AnnouncementCount,

                CAST(0 AS BIT) AS IsMember

            FROM CommunityForum f

            INNER JOIN Customer c
                ON c.customerID = f.CreatedBy

            WHERE f.Status <> 'deleted'

            ORDER BY f.CreatedAt DESC;
        ";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Forum forum = new Forum();

                            forum.ForumID = Convert.ToInt32(reader["ForumID"]);
                            forum.ForumName = Convert.ToString(reader["ForumName"]);
                            forum.Description = Convert.ToString(reader["Description"]);
                            forum.Status = Convert.ToString(reader["Status"]);
                            forum.CreatedBy = Convert.ToInt32(reader["CreatedBy"]);
                            forum.CreatedByName = Convert.ToString(reader["CreatedByName"]);
                            forum.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                            forum.MemberCount = Convert.ToInt32(reader["MemberCount"]);
                            forum.PostCount = Convert.ToInt32(reader["PostCount"]);
                            forum.AnnouncementCount = Convert.ToInt32(reader["AnnouncementCount"]);
                            forum.IsMember = false;

                            forums.Add(forum);
                        }
                    }
                }
            }

            return forums;
        }
        public bool IsForumActiveForPost(int postID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            SELECT f.Status
            FROM CommunityPost p
            INNER JOIN CommunityForum f
                ON f.ForumID = p.ForumID
            WHERE p.PostID = @PostID;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@PostID", SqlDbType.Int).Value = postID;
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null
                        && string.Equals(
                            Convert.ToString(result),
                            "active",
                            StringComparison.OrdinalIgnoreCase);
                }
            }
        }
    }
}