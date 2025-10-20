using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Infrastructure;
using TestingPlatform.Models;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Tests : ControllerBase
    {
        private readonly AppDbContext _db;

        public Tests(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTests()
        {
            var items = await _db.Tests
                .Include(t => t.Questions)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTestById(int id)
        {
            if (id <= 0) return BadRequest("Некорректный id");
            var entity = await _db.Tests.Include(t=>t.Questions).FirstOrDefaultAsync(t => t.Id == id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }
        [HttpPost]
        public async Task<IActionResult> CreateTest([FromBody] Test test)
        {
            _db.Tests.Add(test);
            await _db.SaveChangesAsync();
            return Created($"/api/tests/{test.Id}", test);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTest(int id, [FromBody] Test update)
        {
            if (id <= 0) return BadRequest("Некорректный id");
            var entity = await _db.Tests.FindAsync(id);
            if (entity == null) return NotFound();
            entity.Title = update.Title;
            entity.Description = update.Description;
            entity.PublishedAt = update.PublishedAt;
            entity.Deadline = update.Deadline;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTest(int id)
        {
            if (id <= 0) return BadRequest("Некорректный  id");
            var entity = await _db.Tests.FindAsync(id);
            if (entity == null) return NotFound();
            _db.Tests.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}