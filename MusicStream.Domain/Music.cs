using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class Music
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AlbumId { get; set; }
        public int DurationSeconds { get; set; }
        public int TrackNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Album Album { get; set; } = null!;
        public virtual ICollection<PlaylistMusic> PlaylistMusics { get; set; } = new List<PlaylistMusic>();
        public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
