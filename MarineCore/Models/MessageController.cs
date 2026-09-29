using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MarineCore.DataAccess;
using MarineCore.Models;

namespace MarineCore.Models
{
    public class MessageController
    {
        private readonly MessageRepository repository;

        public MessageController()
        {
            repository = new MessageRepository();
        }

        public List<DirectMessage> GetConversation(
            int currentCustomerID,
            int otherCustomerID)
        {
            return repository.GetConversation(
                currentCustomerID,
                otherCustomerID);
        }

        public List<DirectMessage> GetContacts(
            int currentCustomerID)
        {
            return repository.GetContacts(
                currentCustomerID);
        }

        public void SendMessage(
            int senderCustomerID,
            int receiverCustomerID,
            string message)
        {
            repository.SendMessage(
                senderCustomerID,
                receiverCustomerID,
                message);
        }

        public void MarkConversationRead(
            int currentCustomerID,
            int otherCustomerID)
        {
            repository.MarkConversationRead(
                currentCustomerID,
                otherCustomerID);
        }
        public void DeleteMessage(
    int messageID,
    int senderCustomerID)
        {
            repository.DeleteMessage(
                messageID,
                senderCustomerID);
        }
        public int GetAdminCustomerID()
        {
            return repository.GetAdminCustomerID();
        }


        public void EnsureWelcomeMessage(
            int adminCustomerID,
            int customerID)
        {
            repository.EnsureWelcomeMessage(
                adminCustomerID,
                customerID);
        }


        public List<DirectMessage> GetAdminInbox(int adminCustomerID)
        {
            return repository.GetAdminInbox(adminCustomerID);
        }
        public Dictionary<int, int> GetUnreadCountsBySender(int adminCustomerID)
        {
            return repository.GetUnreadCountsBySender(adminCustomerID);
        }


        public int GetTotalUnreadCount(int adminCustomerID)
        {
            return repository.GetTotalUnreadCount(adminCustomerID);
        }
        public int GetUnreadCountForCustomer(int customerID)
        {
            return repository.GetUnreadCountForCustomer(customerID);
        }
    }
}