using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStream.Domain;
using MusicStream.Infrastructure;

namespace MusicStreamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BandController : ControllerBase
    {
        private readonly IRepository<Band> _bandRepository;
        private readonly MusicStreamDbContext _context;

        public BandController(IRepository<Band> bandRepository, MusicStreamDbContext context)
        {
            _bandRepository = bandRepository;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBands()
        {
            var bands = await _context.Bands.Include(b => b.Albums).ToListAsync();
            return Ok(bands.Select(b => new
            {
                b.Id,
                b.Name,
                b.Description,
                albumCount = b.Albums.Count
            }));
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchBands([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query))
                return BadRequest("Digite o nome da banda");

            var bands = await _context.Bands
                .Where(b => b.Name.Contains(query))
                .Include(b => b.Albums)
                .ToListAsync();

            return Ok(bands.Select(b => new
            {
                b.Id,
                b.Name,
                b.Description,
                albumCount = b.Albums.Count
            }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBandById(int id)
        {
            var band = await _context.Bands
                .Include(b => b.Albums)
                .ThenInclude(a => a.Musics)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (band == null)
                return NotFound("Banda não encontrada");

            return Ok(new
            {
                band.Id,
                band.Name,
                band.Description,
                albums = band.Albums.Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.ReleaseYear,
                    musicCount = a.Musics.Count
                })
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateBand([FromBody] CreateBandRequest request)
        {
            var band = new Band
            {
                Name = request.Name,
                Description = request.Description
            };

            await _bandRepository.AddAsync(band);
            await _bandRepository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBandById), new { id = band.Id }, band);
        }
    }

    public class CreateBandRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}