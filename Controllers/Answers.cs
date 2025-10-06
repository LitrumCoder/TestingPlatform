using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Answers : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllAnswers() => Ok("Список всех ответов");

        [HttpGet("{id}")]
        public IActionResult GetAnswerById(int id)
        {
            if (id == 1)
                return Ok("Ответ 1");
            return NotFound();
        }

        [HttpGet("by-test/{testId}")]
        public IActionResult GetAnswersByTestId(int testId) => Ok($"Отвтеы для теста {testId}");

        [HttpPost]
        public IActionResult CreateAnswer() => Created("/api/answers/1", "Ответ создан");

        [HttpPut("{id}")]
        public IActionResult UpdateAnswer(int id) => NoContent();

        [HttpDelete("{id}")]
        public IActionResult DeleteAnswer(int id) => NoContent();
    }
}
