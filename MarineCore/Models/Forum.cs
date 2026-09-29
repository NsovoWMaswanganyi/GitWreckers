using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    public class Forum
    {
        public int ForumID { get; set; }

        public string ForumName { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public int CreatedBy { get; set; }

        public string CreatedByName { get; set; }

        public System.DateTime CreatedAt { get; set; }

        public int MemberCount { get; set; }

        public int PostCount { get; set; }

        public int AnnouncementCount { get; set; }

        public bool IsMember { get; set; }
    }
}