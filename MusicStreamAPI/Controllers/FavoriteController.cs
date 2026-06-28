using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStream.Domain;
using MusicStream.Infrastructure;

namespace MusicStreamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteController : ControllerBase
    {
        private readonly IRepository<Favorite> _favoriteRepository;
        private readonly MusicStreamDbContext _context;

        public FavoriteController(
            IRepository<Favorite> favoriteRepository,
            MusicStreamDbContext context)
        {
            _favoriteRepository = favoriteRepository;
            _context = context;
        }

        [HttpPost("music")]
        public async Task<IActionResult> FavoriteMusic([FromBody] FavoriteMusicRequest request)
        {
            // Verificar se já é favorito
            var existing = (await _favoriteRepository.FindAsync(f =>
                f.UserId == request.UserId && f.MusicId == request.MusicId))
                .FirstOrDefault();

            if (existing != null)
                return BadRequest("Música já está nos favoritos");

            var favorite = new Favorite
            {
                UserId = request.UserId,
                MusicId = request.MusicId
            };

            await _favoriteRepository.AddAsync(favorite);
            await _favoriteRepository.SaveChangesAsync();

            return Ok(new { message = "Música adicionada aos favoritos" });
        }

        [HttpPost("band")]
        public async Task<IActionResult> FavoriteBand([FromBody] FavoriteBandRequest request)
        {
            var existing = (await _favoriteRepository.FindAsync(f =>
                f.UserId == request.UserId && f.BandId == request.BandId))
                .FirstOrDefault();

            if (existing != null)
                return BadRequest("Banda já está nos favoritos");

            var favorite = new Favorite
            {
                UserId = request.UserId,
                BandId = request.BandId
            };

            await _favoriteRepository.AddAsync(favorite);
            await _favoriteRepository.SaveChangesAsync();

            return Ok(new { message = "Banda adicionada aos favoritos" });
        }

        [HttpGet("user/{userId}/musics")]
        public async Task<IActionResult> GetFavoriteMusics(int userId)
        {
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId && f.MusicId.HasValue)
                .Include(f => f.Music)
                .ThenInclude(m => m.Album)
                .ThenInclude(a => a.Band)
                .ToListAsync();

            return Ok(favorites.Select(f => new
            {
                f.Id,
                musicId = f.Music.Id,
                f.Music.Title,
                f.Music.DurationSeconds,
                bandName = f.Music.Album.Band.Name
            }));
        }

        [HttpGet("user/{userId}/bands")]
        public async Task<IActionResult> GetFavoriteBands(int userId)
        {
            var favorites = await _context.Favorites
                .Where(f => f.UserId == userId && f.BandId.HasValue)
                .Include(f => f.Band)
                .ToListAsync();

            return Ok(favorites.Select(f => new
            {
                f.Id,
                bandId = f.Band.Id,
                f.Band.Name,
                f.Band.Description
            }));
        }

        [HttpDelete("music/{userId}/{musicId}")]
        public async Task<IActionResult> RemoveFavoriteMusic(int userId, int musicId)
        {
            var favorite = (await _favoriteRepository.FindAsync(f =>
                f.UserId == userId && f.MusicId == musicId))
                .FirstOrDefault();

            if (favorite == null)
                return NotFound("Música não está nos favoritos");

            await _favoriteRepository.DeleteAsync(favorite);
            await _favoriteRepository.SaveChangesAsync();

            return Ok(new { message = "Música removida dos favoritos" });
        }

        [HttpDelete("band/{userId}/{bandId}")]
        public async Task<IActionResult> RemoveFavoriteBand(int userId, int bandId)
        {
            var favorite = (await _favoriteRepository.FindAsync(f =>
                f.UserId == userId && f.BandId == bandId))
                .FirstOrDefault();

            if (favorite == null)
                return NotFound("Banda não está nos favoritos");

            await _favoriteRepository.DeleteAsync(favorite);
            await _favoriteRepository.SaveChangesAsync();

            return Ok(new { message = "Banda removida dos favoritos" });
        }

        [HttpGet("user/{userId}/is-favorite-music/{musicId}")]
        public async Task<IActionResult> IsFavoriteMusic(int userId, int musicId)
        {
            var favorite = (await _favoriteRepository.FindAsync(f =>
                f.UserId == userId && f.MusicId == musicId))
                .FirstOrDefault();

            return Ok(new { isFavorite = favorite != null });
        }

        [HttpGet("user/{userId}/is-favorite-band/{bandId}")]
        public async Task<IActionResult> IsFavoriteBand(int userId, int bandId)
        {
            var favorite = (await _favoriteRepository.FindAsync(f =>
                f.UserId == userId && f.BandId == bandId))
                .FirstOrDefault();

            return Ok(new { isFavorite = favorite != null });
        }
    }

    public class FavoriteMusicRequest
    {
        public int UserId { get; set; }
        public int MusicId { get; set; }
    }

    public class FavoriteBandRequest
    {
        public int UserId { get; set; }
        public int BandId { get; set; }
    }
}