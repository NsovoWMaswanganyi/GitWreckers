import { useState } from "react";
import { Card } from "./ui/card";
import { Input } from "./ui/input";
import { Button } from "./ui/button";
import { Badge } from "./ui/badge";
import { MessageSquare, Send, User } from "lucide-react";

interface Message {
  id: string;
  from: string;
  fromId: string;
  to: string;
  toId: string;
  content: string;
  timestamp: string;
  read: boolean;
}

interface MessagingSystemProps {
  currentUserId: string;
  currentUserName: string;
  userRole: "customer" | "owner";
  messages: Message[];
  onSendMessage: (message: Omit<Message, "id" | "timestamp" | "read">) => void;
}

export function MessagingSystem({
  currentUserId,
  currentUserName,
  userRole,
  messages,
  onSendMessage
}: MessagingSystemProps) {
  const [newMessage, setNewMessage] = useState("");
  const [selectedRecipient, setSelectedRecipient] = useState(
    userRole === "customer" ? "owner-1" : ""
  );

  const recipients = userRole === "owner"
    ? [
        { id: "1", name: "Captain James Morgan" },
        { id: "2", name: "Sarah Thompson" },
        { id: "3", name: "Michael van der Berg" }
      ]
    : [{ id: "owner-1", name: "Seagull Engine Support" }];

  const conversationMessages = messages
    .filter(
      m =>
        (m.fromId === currentUserId && m.toId === selectedRecipient) ||
        (m.toId === currentUserId && m.fromId === selectedRecipient)
    )
    .sort((a, b) => new Date(a.timestamp).getTime() - new Date(b.timestamp).getTime());

  const unreadCount = messages.filter(
    m => m.toId === currentUserId && !m.read
  ).length;

  const handleSend = () => {
    if (!newMessage.trim() || !selectedRecipient) return;

    const recipientName =
      recipients.find(r => r.id === selectedRecipient)?.name || "Unknown";

    onSendMessage({
      from: currentUserName,
      fromId: currentUserId,
      to: recipientName,
      toId: selectedRecipient,
      content: newMessage
    });

    setNewMessage("");
  };

  return (
    <Card className="p-4 h-[600px] flex flex-col">
      <div className="flex items-center justify-between mb-4">
        <h2 className="text-xl flex items-center gap-2" style={{ color: '#1F3042' }}>
          <MessageSquare className="w-5 h-5" />
          Messages
        </h2>
        {unreadCount > 0 && (
          <Badge className="text-white" style={{ backgroundColor: '#DC2626' }}>
            {unreadCount} new
          </Badge>
        )}
      </div>

      {userRole === "owner" && (
        <div className="mb-4">
          <label className="text-sm mb-2 block" style={{ color: '#1F3042' }}>
            Select Customer:
          </label>
          <select
            value={selectedRecipient}
            onChange={(e) => setSelectedRecipient(e.target.value)}
            className="w-full p-2 border rounded"
            style={{
              backgroundColor: '#ffffff',
              borderColor: '#8B6F47',
              color: '#000000'
            }}
          >
            <option value="" style={{ color: '#06B6D4' }}>Choose a customer...</option>
            {recipients.map(r => (
              <option key={r.id} value={r.id} style={{ color: '#000000' }}>
                {r.name}
              </option>
            ))}
          </select>
        </div>
      )}

      <div className="flex-1 overflow-y-auto mb-4 space-y-3 p-3 rounded" style={{ backgroundColor: '#F0F4F8' }}>
        {!selectedRecipient ? (
          <div className="flex items-center justify-center h-full" style={{ color: '#5881A6' }}>
            <p className="text-center">
              {userRole === "owner" ? "Select a customer to view conversation" : "Start a conversation"}
            </p>
          </div>
        ) : conversationMessages.length === 0 ? (
          <div className="flex items-center justify-center h-full" style={{ color: '#5881A6' }}>
            <p className="text-center">No messages yet. Start the conversation!</p>
          </div>
        ) : (
          conversationMessages.map((msg) => {
            const isOwn = msg.fromId === currentUserId;
            return (
              <div
                key={msg.id}
                className={`flex ${isOwn ? 'justify-end' : 'justify-start'}`}
              >
                <div
                  className={`max-w-[70%] p-3 rounded-lg ${
                    isOwn ? 'rounded-br-none' : 'rounded-bl-none'
                  }`}
                  style={{
                    backgroundColor: isOwn ? '#8B6F47' : '#ffffff',
                    color: isOwn ? '#ffffff' : '#1F3042'
                  }}
                >
                  <div className="flex items-center gap-2 mb-1">
                    <User className="w-3 h-3" />
                    <span className="text-xs opacity-80">{msg.from}</span>
                  </div>
                  <p className="text-sm">{msg.content}</p>
                  <p className="text-xs mt-1 opacity-70">
                    {new Date(msg.timestamp).toLocaleTimeString([], {
                      hour: '2-digit',
                      minute: '2-digit'
                    })}
                  </p>
                </div>
              </div>
            );
          })
        )}
      </div>

      <div className="flex gap-2">
        <Input
          placeholder="Type your message..."
          value={newMessage}
          onChange={(e) => setNewMessage(e.target.value)}
          onKeyPress={(e) => e.key === 'Enter' && handleSend()}
          disabled={!selectedRecipient}
          style={{
            backgroundColor: '#ffffff',
            borderColor: '#8B6F47',
            color: '#000000'
          }}
        />
        <Button
          onClick={handleSend}
          disabled={!newMessage.trim() || !selectedRecipient}
          className="text-white"
          style={{ backgroundColor: '#8B6F47' }}
        >
          <Send className="w-4 h-4" />
        </Button>
      </div>
    </Card>
  );
}
