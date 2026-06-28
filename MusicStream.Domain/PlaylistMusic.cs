using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class PlaylistMusic
    {
        public int Id { get; set; }
        public int PlaylistId { get; set; }
        public int MusicId { get; set; }
        public int Position { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public virtual Playlist Playlist { get; set; } = null!;
        public virtual Music Music { get; set; } = null!;   
    }
}