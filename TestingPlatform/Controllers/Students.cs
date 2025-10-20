using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Infrastructure;
using TestingPlatform.Models;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Students : ControllerBase
    {
        private readonly AppDbContext _db;

        public Students(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var items = await _db.Students
                .Include(s => s.User)
                .Include(s => s.StudentGroups)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetStudentsById(int id)
        {
            if (id <= 0) return BadRequest("Некорректный id");
            var entity = await _db.Students.Include(s=>s.User).FirstOrDefaultAsync(s => s.Id == id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] Student student)
        {
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            return Created($"/api/students/{student.Id}", student);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student update)
        {
            if (id <= 0) return BadRequest("Некорректный id");
            var entity = await _db.Students.FindAsync(id);
            if (entity == null) return NotFound();
            entity.Phone = update.Phone;
            entity.VkProfileLink = update.VkProfileLink;
            await _db.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (id <= 0) return BadRequest("Некорректный  id");
            var entity = await _db.Students.FindAsync(id);
            if (entity == null) return NotFound();
            _db.Students.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }

    }
}