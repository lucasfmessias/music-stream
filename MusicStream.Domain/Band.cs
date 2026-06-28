using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class Band
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Album> Albums { get; set; } = new List<Album>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}