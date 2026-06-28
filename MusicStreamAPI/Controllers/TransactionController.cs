using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStream.Domain;
using MusicStream.Infrastructure;

namespace MusicStreamAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IRepository<User> _userRepository;
        private readonly MusicStreamDbContext _context;

        public TransactionController(
            IRepository<Transaction> transactionRepository,
            IRepository<User> userRepository,
            MusicStreamDbContext context)
        {
            _transactionRepository = transactionRepository;
            _userRepository = userRepository;
            _context = context;
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> AuthorizeTransaction([FromBody] AuthorizeTransactionRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                return NotFound("Usuário não encontrado");

            // Simular autorização de gateway de pagamento
            var isAuthorized = SimulatePaymentGateway(user.Email, request.Amount, request.Plan);

            var transaction = new Transaction
            {
                UserId = request.UserId,
                Amount = request.Amount,
                Description = $"Assinatura {request.Plan}",
                Status = isAuthorized ? "authorized" : "declined",
                AuthorizedAt = isAuthorized ? DateTime.UtcNow : null
            };

            await _transactionRepository.AddAsync(transaction);

            if (isAuthorized)
            {
                user.SubscriptionPlan = request.Plan;
                await _userRepository.UpdateAsync(user);
            }

            await _transactionRepository.SaveChangesAsync();

            return Ok(new
            {
                transactionId = transaction.Id,
                status = transaction.Status,
                message = isAuthorized ? "Transação autorizada" : "Transação recusada",
                amount = transaction.Amount,
                plan = request.Plan
            });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserTransactions(int userId)
        {
            var transactions = await _context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Ok(transactions.Select(t => new
            {
                t.Id,
                t.Amount,
                t.Status,
                t.Description,
                t.CreatedAt
            }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return NotFound("Transação não encontrada");

            return Ok(new
            {
                transaction.Id,
                transaction.UserId,
                transaction.Amount,
                transaction.Status,
                transaction.Description,
                transaction.CreatedAt,
                transaction.AuthorizedAt
            });
        }

        private bool SimulatePaymentGateway(string email, decimal amount, string plan)
        {
            // Simulação: aceita se amount == 20.00 (plano premium)
            // Rejeita se amount == 0 (plano free) ou values incomuns

            if (amount == 0)
                return true; // Free é sempre autorizado

            if (amount == 9.99m || amount == 20.00m)
            {
                // 80% de chance de autorização
                return new Random().Next(1, 101) <= 80;
            }

            return false;
        }
    }

    public class AuthorizeTransactionRequest
    {
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Plan { get; set; } // free, basic, premium
    }
}