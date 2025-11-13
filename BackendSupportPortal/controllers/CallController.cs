using Microsoft.AspNetCore.Mvc;
using BackendSupportPortal.Data;
using BackendSupportPortal.Models;

namespace BackendSupportPortal.Controllers
{
    // Yeh class ek API controller hai jo call-related endpoints handle karti hai
    [ApiController]
    [Route("api/[controller]")] // API route set kar raha hai: api/call
    public class CallController : ControllerBase
    {
        // Database context ka object (AppDbContext) inject ho raha hai
        private readonly AppDbContext _context;

        // Constructor - jab yeh controller banega, to context inject hoga
        public CallController(AppDbContext context)
        {
            _context = context;
        }

        // GET request: api/call/by-number/{phoneNumber}
        // Iss endpoint se hum kisi phone number ke saare calls fetch kar sakte hain
        [HttpGet("by-number/{phoneNumber}")]
        public IActionResult GetByPhoneNumber(string phoneNumber)
        {
            // Database me se saare calls nikaal rahe hain jinke phone number match karte hain
            var calls = _context.Calls.Where(c => c.PhoneNumber == phoneNumber).ToList();

            // Agar koi call nahi mila to NotFound response bhej rahe hain
            if (calls.Count == 0)
                return NotFound("Is number ke liye koi call nahi mila.");

            // Agar calls mil gaye to unhe OK (200) ke sath return kar rahe hain
            return Ok(calls);
        }
    }
}
