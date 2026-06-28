using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "pending"; // pending, authorized, declined
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AuthorizedAt { get; set; }

        public virtual User User { get; set; } = null!;
    }
}