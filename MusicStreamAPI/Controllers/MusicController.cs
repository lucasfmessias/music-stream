using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStream.Domain;
using MusicStream.Infrastructure;

namespace MusicStreamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicController : ControllerBase
    {
        private readonly IRepository<Music> _musicRepository;
        private readonly MusicStreamDbContext _context;

        public MusicController(IRepository<Music> musicRepository, MusicStreamDbContext context)
        {
            _musicRepository = musicRepository;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMusics()
        {
            var musics = await _context.Musics
                .Include(m => m.Album)
                .ThenInclude(a => a.Band)
                .ToListAsync();

            return Ok(musics.Select(m => new
            {
                m.Id,
                m.Title,
                m.DurationSeconds,
                albumName = m.Album.Title,
                bandName = m.Album.Band.Name
            }));
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchMusics([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query))
                return BadRequest("Digite o nome da música");

            var musics = await _context.Musics
                .Where(m => m.Title.Contains(query))
                .Include(m => m.Album)
                .ThenInclude(a => a.Band)
                .ToListAsync();

            return Ok(musics.Select(m => new
            {
                m.Id,
                m.Title,
                m.DurationSeconds,
                albumName = m.Album.Title,
                bandName = m.Album.Band.Name
            }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMusicById(int id)
        {
            var music = await _context.Musics
                .Include(m => m.Album)
                .ThenInclude(a => a.Band)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (music == null)
                return NotFound("Música não encontrada");

            return Ok(new
            {
                music.Id,
                music.Title,
                music.DurationSeconds,
                music.TrackNumber,
                albumName = music.Album.Title,
                bandName = music.Album.Band.Name
            });
        }

        [HttpGet("album/{albumId}")]
        public async Task<IActionResult> GetMusicsByAlbum(int albumId)
        {
            var musics = await _context.Musics
                .Where(m => m.AlbumId == albumId)
                .Include(m => m.Album)
                .ThenInclude(a => a.Band)
                .OrderBy(m => m.TrackNumber)
                .ToListAsync();

            return Ok(musics.Select(m => new
            {
                m.Id,
                m.Title,
                m.DurationSeconds,
                m.TrackNumber
            }));
        }

        [HttpPost]
        public async Task<IActionResult> CreateMusic([FromBody] CreateMusicRequest request)
        {
            var music = new Music
            {
                Title = request.Title,
                AlbumId = request.AlbumId,
                DurationSeconds = request.DurationSeconds,
                TrackNumber = request.TrackNumber
            };

            await _musicRepository.AddAsync(music);
            await _musicRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMusicById), new { id = music.Id }, music);
        }
    }

    public class CreateMusicRequest
    {
        public string Title { get; set; }
        public int AlbumId { get; set; }
        public int DurationSeconds { get; set; }
        public int TrackNumber { get; set; }
    }
}