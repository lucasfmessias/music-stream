using System;
using System.Collections.Generic;
using System.Text;

namespace MusicStream.Domain
{
    public class Favorite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? MusicId { get; set; }
        public int? BandId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; } = null!;
        public virtual Music Music { get; set; } = null!;
        public virtual Band Band { get; set; } = null!;
    }
}
