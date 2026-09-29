using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MarineCore.Models;
using System.Data;
using System.Data.SqlClient;

namespace MarineCore.DataAccess
{
    public class MessageRepository
    {
        // =========================================================
        // GET CONVERSATION
        // =========================================================

        public List<DirectMessage> GetConversation(
            int currentCustomerID,
            int otherCustomerID)
        {
            List<DirectMessage> messages =
                new List<DirectMessage>();

            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    SELECT
                        m.MessageID,

                        m.SenderCustomerID,

                        m.ReceiverCustomerID,

                        LTRIM(RTRIM(
                            ISNULL(
                                sender.customerFname,
                                ''
                            )
                            + ' ' +
                            ISNULL(
                                sender.customerLname,
                                ''
                            )
                        )) AS SenderName,

                        LTRIM(RTRIM(
                            ISNULL(
                                receiver.customerFname,
                                ''
                            )
                            + ' ' +
                            ISNULL(
                                receiver.customerLname,
                                ''
                            )
                        )) AS ReceiverName,

                        m.MessageText,

                        m.SentAt,

                        m.IsRead

                    FROM DirectMessage m

                    INNER JOIN Customer sender
                        ON sender.customerID =
                           m.SenderCustomerID

                    INNER JOIN Customer receiver
                        ON receiver.customerID =
                           m.ReceiverCustomerID

                    WHERE
                    (
                        m.SenderCustomerID =
                            @CurrentCustomerID

                        AND

                        m.ReceiverCustomerID =
                            @OtherCustomerID
                    )

                    OR

                    (
                        m.SenderCustomerID =
                            @OtherCustomerID

                        AND

                        m.ReceiverCustomerID =
                            @CurrentCustomerID
                    )

                    ORDER BY
                        m.SentAt ASC;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@CurrentCustomerID",
                        SqlDbType.Int).Value =
                        currentCustomerID;

                    command.Parameters.Add(
                        "@OtherCustomerID",
                        SqlDbType.Int).Value =
                        otherCustomerID;

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DirectMessage message =
                                new DirectMessage();

                            message.MessageID =
                                Convert.ToInt32(
                                    reader["MessageID"]);

                            message.SenderCustomerID =
                                Convert.ToInt32(
                                    reader["SenderCustomerID"]);

                            message.ReceiverCustomerID =
                                Convert.ToInt32(
                                    reader["ReceiverCustomerID"]);

                            message.SenderName =
                                Convert.ToString(
                                    reader["SenderName"]);

                            message.ReceiverName =
                                Convert.ToString(
                                    reader["ReceiverName"]);

                            message.MessageText =
                                Convert.ToString(
                                    reader["MessageText"]);

                            message.SentAt =
                                Convert.ToDateTime(
                                    reader["SentAt"]);

                            message.IsRead =
                                Convert.ToBoolean(
                                    reader["IsRead"]);

                            messages.Add(message);
                        }
                    }
                }
            }

            return messages;
        }


        // =========================================================
        // GET CUSTOMER CONTACTS
        // =========================================================

        public List<DirectMessage> GetContacts(
            int currentCustomerID)
        {
            List<DirectMessage> contacts =
                new List<DirectMessage>();

            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    WITH LatestMessages AS
                    (
                        SELECT
                            CASE
                                WHEN SenderCustomerID =
                                     @CustomerID
                                THEN ReceiverCustomerID

                                ELSE SenderCustomerID
                            END AS OtherCustomerID,

                            MessageText,

                            SentAt,

                            IsRead,

                            ROW_NUMBER() OVER
                            (
                                PARTITION BY
                                CASE
                                    WHEN SenderCustomerID =
                                         @CustomerID
                                    THEN ReceiverCustomerID

                                    ELSE SenderCustomerID
                                END

                                ORDER BY SentAt DESC
                            ) AS RowNumber

                        FROM DirectMessage

                        WHERE
                            SenderCustomerID =
                                @CustomerID

                            OR

                            ReceiverCustomerID =
                                @CustomerID
                    )

                    SELECT
                        lm.OtherCustomerID,

                        LTRIM(RTRIM(
                            ISNULL(
                                c.customerFname,
                                ''
                            )
                            + ' ' +
                            ISNULL(
                                c.customerLname,
                                ''
                            )
                        )) AS OtherCustomerName,

                        lm.MessageText,

                        lm.SentAt,

                        lm.IsRead

                    FROM LatestMessages lm

                    INNER JOIN Customer c
                        ON c.customerID =
                           lm.OtherCustomerID

                    WHERE lm.RowNumber = 1

                    ORDER BY lm.SentAt DESC;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@CustomerID",
                        SqlDbType.Int).Value =
                        currentCustomerID;

                    connection.Open();

                    using (SqlDataReader reader =
                           command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DirectMessage message =
                                new DirectMessage();

                            message.ReceiverCustomerID =
                                Convert.ToInt32(
                                    reader["OtherCustomerID"]);

                            message.ReceiverName =
                                Convert.ToString(
                                    reader["OtherCustomerName"]);

                            message.MessageText =
                                Convert.ToString(
                                    reader["MessageText"]);

                            message.SentAt =
                                Convert.ToDateTime(
                                    reader["SentAt"]);

                            message.IsRead =
                                Convert.ToBoolean(
                                    reader["IsRead"]);

                            contacts.Add(message);
                        }
                    }
                }
            }

            return contacts;
        }


        // =========================================================
        // SEND MESSAGE
        // =========================================================

        public void SendMessage(
            int senderCustomerID,
            int receiverCustomerID,
            string message)
        {
            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    INSERT INTO DirectMessage
                    (
                        SenderCustomerID,
                        ReceiverCustomerID,
                        MessageText
                    )

                    VALUES
                    (
                        @SenderCustomerID,
                        @ReceiverCustomerID,
                        @MessageText
                    );
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@SenderCustomerID",
                        SqlDbType.Int).Value =
                        senderCustomerID;

                    command.Parameters.Add(
                        "@ReceiverCustomerID",
                        SqlDbType.Int).Value =
                        receiverCustomerID;

                    command.Parameters.Add(
                        "@MessageText",
                        SqlDbType.NVarChar).Value =
                        message;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // MARK MESSAGES AS READ
        // =========================================================

        public void MarkConversationRead(
            int currentCustomerID,
            int otherCustomerID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())

            {
                string sql = @"
                    UPDATE DirectMessage

                    SET IsRead = 1

                    WHERE
                        SenderCustomerID =
                            @OtherCustomerID

                        AND

                        ReceiverCustomerID =
                            @CurrentCustomerID

                        AND IsRead = 0;
                ";

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@OtherCustomerID",
                        SqlDbType.Int).Value =
                        otherCustomerID;

                    command.Parameters.Add(
                        "@CurrentCustomerID",
                        SqlDbType.Int).Value =
                        currentCustomerID;

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }
        }
        public void DeleteMessage(
    int messageID,
    int senderCustomerID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            DELETE FROM DirectMessage
            WHERE MessageID = @MessageID
              AND SenderCustomerID = @SenderCustomerID;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@MessageID", SqlDbType.Int).Value = messageID;

                    command.Parameters.Add(
                        "@SenderCustomerID", SqlDbType.Int).Value = senderCustomerID;

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        // =========================================================
        // GET ADMIN CUSTOMER ID
        // =========================================================

        public int GetAdminCustomerID()
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            SELECT TOP 1 customerID
            FROM Customer
            WHERE UserRole = 'Admin'
              AND (isInactive = 0 OR isInactive IS NULL)
            ORDER BY customerID ASC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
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
        // ENSURE WELCOME MESSAGE EXISTS
        // =========================================================

        public void EnsureWelcomeMessage(
            int adminCustomerID,
            int customerID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            IF NOT EXISTS
            (
                SELECT 1
                FROM DirectMessage
                WHERE SenderCustomerID = @AdminID
                  AND ReceiverCustomerID = @CustomerID
            )
            BEGIN
                INSERT INTO DirectMessage
                (
                    SenderCustomerID,
                    ReceiverCustomerID,
                    MessageText,
                    IsRead
                )
                VALUES
                (
                    @AdminID,
                    @CustomerID,
                    @WelcomeText,
                    0
                );
            END;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@AdminID", SqlDbType.Int).Value = adminCustomerID;

                    command.Parameters.Add(
                        "@CustomerID", SqlDbType.Int).Value = customerID;

                    command.Parameters.Add(
                        "@WelcomeText", SqlDbType.NVarChar).Value =
                        "Thank you for contacting MarineCore. " +
                        "A member of our team will respond to your query shortly.";

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // GET CONVERSATIONS FOR ADMIN (list of customers)
        // =========================================================

        public List<DirectMessage> GetAdminInbox(int adminCustomerID)
        {
            List<DirectMessage> contacts = new List<DirectMessage>();

            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            WITH LatestMessages AS
            (
                SELECT
                    CASE
                        WHEN SenderCustomerID = @AdminID
                        THEN ReceiverCustomerID
                        ELSE SenderCustomerID
                    END AS OtherCustomerID,

                    MessageText,
                    SentAt,
                    IsRead,

                    ROW_NUMBER() OVER
                    (
                        PARTITION BY
                        CASE
                            WHEN SenderCustomerID = @AdminID
                            THEN ReceiverCustomerID
                            ELSE SenderCustomerID
                        END
                        ORDER BY SentAt DESC
                    ) AS RowNumber

                FROM DirectMessage
                WHERE SenderCustomerID = @AdminID
                   OR ReceiverCustomerID = @AdminID
            )
            SELECT
                lm.OtherCustomerID,
                LTRIM(RTRIM(
                    ISNULL(c.customerFname, '') +
                    ' ' +
                    ISNULL(c.customerLname, '')
                )) AS OtherCustomerName,
                lm.MessageText,
                lm.SentAt,
                lm.IsRead
            FROM LatestMessages lm
            INNER JOIN Customer c
                ON c.customerID = lm.OtherCustomerID
            WHERE lm.RowNumber = 1
            ORDER BY lm.SentAt DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@AdminID", SqlDbType.Int).Value = adminCustomerID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DirectMessage msg = new DirectMessage();

                            msg.ReceiverCustomerID =
                                Convert.ToInt32(reader["OtherCustomerID"]);

                            msg.ReceiverName =
                                Convert.ToString(reader["OtherCustomerName"]);

                            msg.MessageText =
                                Convert.ToString(reader["MessageText"]);

                            msg.SentAt =
                                Convert.ToDateTime(reader["SentAt"]);

                            msg.IsRead =
                                Convert.ToBoolean(reader["IsRead"]);

                            contacts.Add(msg);
                        }
                    }
                }
            }

            return contacts;
        }
        // =========================================================
        // GET UNREAD COUNTS PER SENDER (for admin inbox)
        // =========================================================

        public Dictionary<int, int> GetUnreadCountsBySender(int adminCustomerID)
        {
            Dictionary<int, int> counts = new Dictionary<int, int>();

            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            SELECT
                SenderCustomerID,
                COUNT(*) AS UnreadCount
            FROM DirectMessage
            WHERE ReceiverCustomerID = @AdminID
              AND IsRead = 0
            GROUP BY SenderCustomerID;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@AdminID", SqlDbType.Int).Value = adminCustomerID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int senderID = Convert.ToInt32(reader["SenderCustomerID"]);
                            int count = Convert.ToInt32(reader["UnreadCount"]);

                            counts[senderID] = count;
                        }
                    }
                }
            }

            return counts;
        }


        // =========================================================
        // GET TOTAL UNREAD COUNT
        // =========================================================

        public int GetTotalUnreadCount(int adminCustomerID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            SELECT COUNT(*)
            FROM DirectMessage
            WHERE ReceiverCustomerID = @AdminID
              AND IsRead = 0;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@AdminID", SqlDbType.Int).Value = adminCustomerID;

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
        public int GetUnreadCountForCustomer(int customerID)
        {
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                string sql = @"
            SELECT COUNT(*)
            FROM DirectMessage
            WHERE ReceiverCustomerID = @CustomerID
              AND IsRead = 0;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add(
                        "@CustomerID", SqlDbType.Int).Value = customerID;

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
    }
}