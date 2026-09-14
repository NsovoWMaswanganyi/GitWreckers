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
    }
}