using Microsoft.AspNetCore.Mvc;
using RegAPI.Data;
using RegAPI.Models;

namespace RegAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CreditController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/credit
        [HttpPost]
        public IActionResult AddCredit(Credit credit)
        {
            _context.Credits.Add(credit);
            _context.SaveChanges();

            //  Important: return ALL records after insert
            var allCredits = _context.Credits.ToList();

            return Ok(allCredits);
        }

        // GET: api/credit
        [HttpGet]
        public IActionResult GetAllCredits()
        {
            return Ok(_context.Credits.ToList());
        }

        // GET: api/credit/adi
        [HttpGet("{username}")]
        public IActionResult GetByUsername(string username)
        {
            var data = _context.Credits
                .Where(c => c.Username == username)
                .ToList();

            return Ok(data);
        }
    }
}