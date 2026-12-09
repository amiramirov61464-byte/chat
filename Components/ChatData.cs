using System;
using System.Collections.Generic;

namespace ChatApp.Components
{
    public static class ChatData
    {
        public class ChatModel
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public string Name { get; set; } = "";
            public List<MessageModel> Messages { get; set; } = new();
        }

        public class MessageModel
        {
            public Guid Id { get; set; } = Guid.NewGuid();
            public string Sender { get; set; } = "";
            public string Text { get; set; } = "";
            public string Time { get; set; } = DateTime.Now.ToString("HH:mm");
            public string? Reaction { get; set; }
        }

        public static List<ChatModel> Chats { get; } = new();
    }
}