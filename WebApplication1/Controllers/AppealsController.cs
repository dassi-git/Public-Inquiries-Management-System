using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyCompany.CustomerSupport.Data;
using MyCompany.CustomerSupport.Models;

namespace MyCompany.CustomerSupport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppealsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private static readonly string[] AllowedStatuses = new[] { "New", "In Treatment", "Closed" };

        public AppealsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/appeals
        [HttpGet]
        public async Task<ActionResult<List<CustomerAppeal>>> GetAll()
        {
            var items = await _db.CustomerAppeals
                .AsNoTracking()
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return Ok(items);
        }

        // PUT: api/appeals/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Status))
                return BadRequest("Status is required.");

            var input = dto.Status.Trim();
            var match = AllowedStatuses.FirstOrDefault(s => string.Equals(s, input, StringComparison.OrdinalIgnoreCase));
            if (match == null)
                return BadRequest($"Invalid status. Allowed values: {string.Join(", ", AllowedStatuses)}");

            var item = await _db.CustomerAppeals.FindAsync(id);
            if (item == null)
                return NotFound();

            item.Status = match;
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }

    public class UpdateStatusDto
    {
        public string Status { get; set; } = null!;
    }
}
