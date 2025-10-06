using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Questions : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllQuwstions() => Ok("Список всех вопросов");

        [HttpGet("{id}")]
        public IActionResult GetQuestionsById(int id)
        {
            if (id == 1) return Ok("Вопрос 1");
            return NotFound();

        }
        [HttpGet("by-test/{testId}")]
        public IActionResult GetQuestionsByTestId(int testId) => Ok($"Вопросы для теста{testId}");

        [HttpPost]
        public IActionResult CreateQuestions() => Created("/api/questions/1", "Вопрос создан");

        [HttpPut("{id}")]
        public IActionResult UpdateQuestion(int id) => NoContent();

        [HttpDelete("{id}")]
        public IActionResult DeleteQuestions() => NoContent();
       

    }
}
