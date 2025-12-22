using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using practice.Extensions;
using practice.Requests.Test;
using practice.Responses.Test;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace practice.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Получить список тестов (для менеджера)
    /// </summary>
    /// <param name="isPublic">Опубликован ли тест</param>
    /// <param name="groupIds">Идентификаторы групп</param>
    /// <param name="studentIds">Идентификаторы студентов</param>
    /// <param name="sortBy">Поле для сортировки (например, "Title" или "PublishedAt")</param>
    /// <param name="sortDescending">Направление сортировки (true -- по убыванию)</param>
    /// <param name="pageNumber">Номер страницы (начинается с 1)</param>
    /// <param name="pageSize">Размер страницы</param>
    /// <remarks>Когда не заданы параметры - приходит полный список тестов</remarks>
    /// <returns></returns>
    [HttpGet("manage")]
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTestsForManager(
        [FromQuery] bool? isPublic = null,
        [FromQuery] List<int>? groupIds = null,
        [FromQuery] List<int>? studentIds = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = true,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10
    )
    {
        var tests = await testRepository.GetAllAsync(
            isPublic,
            groupIds,
            studentIds,
            sortBy,
            sortDescending,
            pageNumber,
            pageSize
        );

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    /// <summary>
    /// Получить список тестов (для студента)
    /// </summary>
    /// <remarks>Тесты, доступные студенту (опубликованные). После добавления авторизации получение id через параметры будет удалено</remarks>
    /// <returns></returns>
    [HttpGet("available")]
    [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status200OK)]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestsForStudent()
    {
        var studentId = HttpContext.TryGetUserId();

        var tests = await testRepository.GetAllForStudentAsync(studentId);

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }
}