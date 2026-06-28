using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string SubscriptionPlan { get; set; } = "free"; // free, basic, premium

        public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
