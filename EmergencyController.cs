using EmergencyServices.Domain.Entities;
using EmergencyServices.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmergencyServices.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmergencyController : ControllerBase
    {
        private readonly EmergencyDbContext _context;

        public EmergencyController(EmergencyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Emergency>>> GetEmergencies()
        {
            return await _context.Emergencies.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Emergency>> CreateEmergency(Emergency emergency)
        {
            emergency.ReportedAt = DateTime.Now;
            _context.Emergencies.Add(emergency);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmergencies), new { id = emergency.Id }, emergency);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmergency(int id)
        {
            var emergency = await _context.Emergencies.FindAsync(id);
            if (emergency == null)
            {
                return NotFound();
            }

            _context.Emergencies.Remove(emergency);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}