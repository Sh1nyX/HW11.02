using System;

namespace WebApplication13.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Text { get; set; } = string.Empty;

        public DateTime DateTime { get; set; }

        public User User { get; set; } = new User();
    }
}