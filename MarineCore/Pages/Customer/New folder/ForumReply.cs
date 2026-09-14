using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    public class ForumReply
    {
        public int ReplyID { get; set; }

        public int PostID { get; set; }

        public int CustomerID { get; set; }

        public string AuthorName { get; set; }

        public string AuthorRole { get; set; }

        public string Content { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}