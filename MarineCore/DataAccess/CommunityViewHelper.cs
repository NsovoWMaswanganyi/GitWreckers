using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MarineCore.DataAccess
{
    /// <summary>
    /// Static helper methods safe to call from <%# %> data-binding
    /// expressions inside Repeater/GridView item templates.
    /// </summary>
    public static class CommunityViewHelper
    {
        // =========================================================
        // HTML ENCODE
        // =========================================================

        public static string Encode(object value)
        {
            return HttpUtility.HtmlEncode(
                Convert.ToString(value));
        }


        // =========================================================
        // INITIALS
        // =========================================================

        public static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "?";
            }

            string[] parts =
                name.Trim()
                    .Split(
                        new[] { ' ' },
                        StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 1)
            {
                return parts[0]
                    .Substring(0, 1)
                    .ToUpper();
            }

            return (
                parts[0].Substring(0, 1)
                +
                parts[parts.Length - 1]
                    .Substring(0, 1)
            ).ToUpper();
        }


        // =========================================================
        // STATUS BADGE CLASS
        // =========================================================

        public static string GetStatusBadgeClass(string status)
        {
            switch ((status ?? "").ToLower())
            {
                case "active":
                    return "bg-success";

                case "paused":
                    return "bg-warning text-dark";

                case "closed":
                    return "bg-secondary";

                case "deleted":
                    return "bg-danger";

                default:
                    return "bg-secondary";
            }
        }
    }
}