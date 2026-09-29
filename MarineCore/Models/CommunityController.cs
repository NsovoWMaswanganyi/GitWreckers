using System;
using System.Collections.Generic;
using MarineCore.DataAccess;
using MarineCore.Models;

namespace MarineCore.Models
{
    public class CommunityController
    {
        private readonly CommunityRepository repository;

        public CommunityController()
        {
            repository = new CommunityRepository();
        }

        // =========================================================
        // FORUMS
        // =========================================================

        public List<Forum> GetForums(int customerID, bool isOwner)
        {
            return repository.GetForums(customerID, isOwner);
        }

        public Forum GetForum(int forumID, int customerID, bool isOwner)
        {
            return repository.GetForum(forumID, customerID, isOwner);
        }

        public List<Forum> GetAllForumsForAdmin()
        {
            return repository.GetAllForumsForAdmin();
        }

        public int CreateForum(string name, string description, int customerID)
        {
            return repository.CreateForum(name, description, customerID);
        }

        public void UpdateForum(int forumID, string name, string description)
        {
            repository.UpdateForum(forumID, name, description);
        }

        public void SetForumStatus(int forumID, string status, int customerID)
        {
            repository.ChangeForumStatus(forumID, status);
        }

        public bool IsForumActiveForPost(int postID)
        {
            return repository.IsForumActiveForPost(postID);
        }

        // =========================================================
        // MEMBERSHIP
        // =========================================================

        public void JoinForum(int forumID, int customerID)
        {
            repository.JoinForum(forumID, customerID);
        }

        public void LeaveForum(int forumID, int customerID)
        {
            repository.LeaveForum(forumID, customerID);
        }

        // =========================================================
        // POSTS
        // =========================================================

        public List<ForumPost> GetPosts(int forumID)
        {
            return repository.GetPosts(forumID);
        }

        public int AddPost(int forumID, int customerID, string content)
        {
            return repository.AddPost(forumID, customerID, content, null);
        }

        public void UpdatePost(
            int postID,
            int customerID,
            bool isOwner,
            string content)
        {
            repository.UpdatePost(postID, customerID, isOwner, content);
        }

        public void DeletePost(int postID, int customerID, bool isOwner)
        {
            repository.DeletePost(postID, customerID, isOwner);
        }

        public void TogglePin(int postID)
        {
            repository.TogglePin(postID);
        }

        // =========================================================
        // REPLIES
        // =========================================================

        public List<ForumReply> GetReplies(int postID)
        {
            return repository.GetReplies(postID);
        }

        // Regular customer reply (membership + active forum required)
        public int AddReply(int postID, int customerID, string content)
        {
            return repository.AddReply(postID, customerID, false, content);
        }

        // Owner/admin reply (bypasses membership + status)
        public int AddReplyAsOwner(int postID, int customerID, string content)
        {
            return repository.AddReply(postID, customerID, true, content);
        }

        public void UpdateReply(
            int replyID,
            int customerID,
            bool isOwner,
            string content)
        {
            repository.UpdateReply(replyID, customerID, isOwner, content);
        }

        public void DeleteReply(int replyID, int customerID, bool isOwner)
        {
            repository.DeleteReply(replyID, customerID, isOwner);
        }

        // =========================================================
        // ANNOUNCEMENTS
        // =========================================================

        public List<ForumAnnouncement> GetAnnouncements(int forumID)
        {
            return repository.GetAnnouncements(forumID);
        }

        public int AddAnnouncement(int forumID,int customerID,string content,string attachmentName)
        {
            return repository.AddAnnouncement(forumID, customerID, content, attachmentName);
        }

        public void DeleteAnnouncement(
            int announcementID,
            int customerID,
            bool isOwner)
        {
            repository.DeleteAnnouncement(announcementID, customerID, isOwner);
        }
    }
}