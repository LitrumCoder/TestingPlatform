using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Infrastructure;
using TestingPlatform.Models;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Questions : ControllerBase
    {
        private readonly AppDbContext _db;

        public Questions(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllQuwstions()
        {
            var items = await _db.Questions.Include(q=>q.Test).ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuestionsById(int id)
        {
            var entity = await _db.Questions.FindAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);

        }
        [HttpGet("by-test/{testId}")]
        public async Task<IActionResult> GetQuestionsByTestId(int testId)
        {
            var items = await _db.Questions.Where(q=>q.TestId==testId).ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestions([FromBody] Question question)
        {
            _db.Questions.Add(question);
            await _db.SaveChangesAsync();
            return Created($"/api/questions/{question.Id}", question);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] Question update)
        {
            var entity = await _db.Questions.FindAsync(id);
            if (entity == null) return NotFound();
            entity.Text = update.Text;
            entity.Number = update.Number;
            entity.Description = update.Description;
            entity.AnswerType = update.AnswerType;
            entity.IsScoring = update.IsScoring;
            entity.MaxScore = update.MaxScore;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestions(int id)
        {
            var entity = await _db.Questions.FindAsync(id);
            if (entity == null) return NotFound();
            _db.Questions.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
       

    }
}