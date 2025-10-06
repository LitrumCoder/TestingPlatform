using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Tests : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllTests() => Ok("Список тетсов ");

        [HttpGet("{id:int}")]
        public IActionResult GetTestById(int id)
        {
            if (id <= 0) return BadRequest("Некорректный id");
            if (id == 1) return Ok("Тест 1");
            return NotFound();
        }
        [HttpPost]
        public IActionResult CreateTest()
        {
            return Created("/api/tests/1", "Создан тест с id 1");
        }
        [HttpPut("{id:int}")]
        public IActionResult UpdateTest(int id)
        {
            if (id <= 0) return BadRequest("Некорректный id");
            if (id != 1) return NotFound();

            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteTest(int id)
        {
            if (id <= 0) return BadRequest("Некорректный  id");
            if (id != 1) return NotFound();
            return NoContent();
        }
    }
}
