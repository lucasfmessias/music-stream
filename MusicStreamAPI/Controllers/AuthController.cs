using Microsoft.AspNetCore.Mvc;
using MusicStream.Domain;
using MusicStream.Infrastructure;

namespace MusicStreamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IRepository<User> _userRepository;

        public AuthController(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Email e senha são obrigatórios");

            var existingUser = (await _userRepository.FindAsync(u => u.Email == request.Email)).FirstOrDefault();
            if (existingUser != null)
                return BadRequest("Email já cadastrado");

            var user = new User
            {
                Email = request.Email,
                Password = request.Password,
                Name = request.Name ?? "Usuário",
                SubscriptionPlan = "free"
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return Ok(new { message = "Usuário criado com sucesso", userId = user.Id });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = (await _userRepository.FindAsync(u => u.Email == request.Email && u.Password == request.Password)).FirstOrDefault();

            if (user == null)
                return Unauthorized("Email ou senha incorretos");

            return Ok(new { message = "Login bem-sucedido", userId = user.Id, email = user.Email, subscriptionPlan = user.SubscriptionPlan });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound("Usuário não encontrado");

            return Ok(new { id = user.Id, email = user.Email, name = user.Name, subscriptionPlan = user.SubscriptionPlan });
        }
    }

    public class RegisterRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}