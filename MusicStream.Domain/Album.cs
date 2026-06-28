using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class Album
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int BandId { get; set; }
        public int ReleaseYear { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Band Band { get; set; } = null!;
        public virtual ICollection<Music> Musics { get; set; } = new List<Music>();
    }
}
