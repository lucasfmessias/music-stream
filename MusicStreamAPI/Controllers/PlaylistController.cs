using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStream.Domain;
using MusicStream.Infrastructure;

namespace MusicStreamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlaylistController : ControllerBase
    {
        private readonly IRepository<Playlist> _playlistRepository;
        private readonly IRepository<PlaylistMusic> _playlistMusicRepository;
        private readonly MusicStreamDbContext _context;

        public PlaylistController(
            IRepository<Playlist> playlistRepository,
            IRepository<PlaylistMusic> playlistMusicRepository,
            MusicStreamDbContext context)
        {
            _playlistRepository = playlistRepository;
            _playlistMusicRepository = playlistMusicRepository;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlaylist([FromBody] CreatePlaylistRequest request)
        {
            var playlist = new Playlist
            {
                Name = request.Name,
                UserId = request.UserId
            };

            await _playlistRepository.AddAsync(playlist);
            await _playlistRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlaylistById), new { id = playlist.Id }, playlist);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlaylistById(int id)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistMusics)
                .ThenInclude(pm => pm.Music)
                .ThenInclude(m => m.Album)
                .ThenInclude(a => a.Band)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (playlist == null)
                return NotFound("Playlist não encontrada");

            return Ok(new
            {
                playlist.Id,
                playlist.Name,
                playlist.UserId,
                musics = playlist.PlaylistMusics.OrderBy(pm => pm.Position).Select(pm => new
                {
                    pm.Music.Id,
                    pm.Music.Title,
                    pm.Music.DurationSeconds,
                    bandName = pm.Music.Album.Band.Name
                })
            });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPlaylists(int userId)
        {
            var playlists = await _context.Playlists
                .Where(p => p.UserId == userId)
                .Include(p => p.PlaylistMusics)
                .ToListAsync();

            return Ok(playlists.Select(p => new
            {
                p.Id,
                p.Name,
                musicCount = p.PlaylistMusics.Count
            }));
        }

        [HttpPost("{playlistId}/musics")]
        public async Task<IActionResult> AddMusicToPlaylist(int playlistId, [FromBody] AddMusicRequest request)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistMusics)
                .FirstOrDefaultAsync(p => p.Id == playlistId);

            if (playlist == null)
                return NotFound("Playlist não encontrada");

            var music = await _context.Musics.FindAsync(request.MusicId);
            if (music == null)
                return NotFound("Música não encontrada");

            var playlistMusic = new PlaylistMusic
            {
                PlaylistId = playlistId,
                MusicId = request.MusicId,
                Position = playlist.PlaylistMusics.Count + 1
            };

            await _playlistMusicRepository.AddAsync(playlistMusic);
            await _playlistMusicRepository.SaveChangesAsync();

            return Ok(new { message = "Música adicionada à playlist" });
        }

        [HttpDelete("{playlistId}/musics/{musicId}")]
        public async Task<IActionResult> RemoveMusicFromPlaylist(int playlistId, int musicId)
        {
            var playlistMusic = await _context.PlaylistMusics
                .FirstOrDefaultAsync(pm => pm.PlaylistId == playlistId && pm.MusicId == musicId);

            if (playlistMusic == null)
                return NotFound("Música não encontrada na playlist");

            await _playlistMusicRepository.DeleteAsync(playlistMusic);
            await _playlistMusicRepository.SaveChangesAsync();

            return Ok(new { message = "Música removida da playlist" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlaylist(int id)
        {
            var playlist = await _playlistRepository.GetByIdAsync(id);
            if (playlist == null)
                return NotFound("Playlist não encontrada");

            await _playlistRepository.DeleteAsync(playlist);
            await _playlistRepository.SaveChangesAsync();

            return Ok(new { message = "Playlist deletada" });
        }
    }

    public class CreatePlaylistRequest
    {
        public string Name { get; set; }
        public int UserId { get; set; }
    }

    public class AddMusicRequest
    {
        public int MusicId { get; set; }
    }
}