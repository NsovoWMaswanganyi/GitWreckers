using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.Models
{
    public class DirectMessage
    {
        public int MessageID { get; set; }

        public int SenderCustomerID { get; set; }

        public int ReceiverCustomerID { get; set; }

        public string SenderName { get; set; }

        public string ReceiverName { get; set; }

        public string MessageText { get; set; }

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }
        public bool HasUnread { get; set; }
    }
}