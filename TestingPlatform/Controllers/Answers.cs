using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Infrastructure;
using TestingPlatform.Models;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Answers : ControllerBase
    {
        private readonly AppDbContext _db;

        public Answers(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAnswers()
        {
            var items = await _db.Answers.Include(a=>a.Question).ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnswerById(int id)
        {
            var entity = await _db.Answers.FindAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpGet("by-test/{testId}")]
        public async Task<IActionResult> GetAnswersByTestId(int testId)
        {
            var items = await _db.Answers
                .Include(a=>a.Question)
                .Where(a=>a.Question.TestId==testId)
                .ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnswer([FromBody] Answer answer)
        {
            _db.Answers.Add(answer);
            await _db.SaveChangesAsync();
            return Created($"/api/answers/{answer.Id}", answer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnswer(int id, [FromBody] Answer update)
        {
            var entity = await _db.Answers.FindAsync(id);
            if (entity == null) return NotFound();
            entity.Text = update.Text;
            entity.IsCorrect = update.IsCorrect;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnswer(int id)
        {
            var entity = await _db.Answers.FindAsync(id);
            if (entity == null) return NotFound();
            _db.Answers.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}