using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    public class ForumAnnouncement
    {
        public int AnnouncementID { get; set; }

        public int ForumID { get; set; }

        public int CustomerID { get; set; }

        public string AuthorName { get; set; }

        public string AuthorRole { get; set; }

        public string Content { get; set; }

        public string AttachmentName { get; set; }

        public DateTime CreatedAt { get; set; }

        //public DateTime? UpdatedAt { get; set; } //ALTER TABLE CommunityAnnouncement DROP COLUMN UpdatedAt;
    }
}