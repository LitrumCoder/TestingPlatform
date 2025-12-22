using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using practice.Requests.Student;
using practice.Responses.Student;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Enums;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentRepository studentRepository, IUserRepository userRepository, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Получить список студентов
    /// </summary>
    /// <param name="groupIds">Идентификаторы групп</param>
    /// <param name="searchName">Поиск по ФИО студента</param>
    /// <param name="sortBy">Поле для сортировки ("LastName", "FirstName", "Id")</param>
    /// <param name="sortDescending">Направление сортировки (true -- по убыванию)</param>
    /// <param name="pageNumber">Номер страницы (начинается с 1)</param>
    /// <param name="pageSize">Размер страницы</param>
    /// <remarks>Если идентификаторы групп не указаны -- придёт полный список студентов</remarks>
    [HttpGet]
    public async Task<IActionResult> GetStudents(
        [FromQuery] List<int>? groupIds = null,
        [FromQuery] string? searchName = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = true,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10
    )
    {
        var students = await studentRepository.GetAllAsync(
            groupIds,
            searchName,
            sortBy,
            sortDescending,
            pageNumber,
            pageSize
        );

        var response = mapper.Map<IEnumerable<StudentResponse>>(students);

        return Ok(response);
    }

    /// <summary>
    /// Получить данные студента по Id
    /// </summary>
    /// <param name="id">Идентификатор студента</param>
    /// <returns></returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStudentById(int id)
    {
        var student = await studentRepository.GetByIdAsync(id);

        return Ok(mapper.Map<StudentResponse>(student));
    }

    /// <summary>
    /// Добавить студента
    /// </summary>
    /// <param name="student">Модель создания студента</param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest student)
    {
        var userDto = new UserDto()
        {
            Login = student.Login,
            Password = student.Password,
            Email = student.Email,
            FirstName = student.FirstName,
            MiddleName = student.MiddleName,
            LastName = student.LastName,
            Role = UserRole.Student
        };
        var userId = await userRepository.CreateAsync(userDto);

        var studentDto = new StudentDto()
        {
            UserId = userId,
            Phone = student.Phone,
            VkProfileLink = student.VkProfileLink
        };

        var studentId = await studentRepository.CreateAsync(studentDto);

        return StatusCode(StatusCodes.Status201Created, new { Id = studentId });
    }

    /// <summary>
    /// Обновить данные о студенте
    /// </summary>
    /// <param name="student">Модель обновления данных о студенте</param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStudent([FromBody] UpdateStudentRequest student)
    {
        await studentRepository.UpdateAsync(mapper.Map<StudentDto>(student));

        return NoContent();
    }

    /// <summary>
    /// Удалить студента
    /// </summary>
    /// <param name="id">Идентификатор студента</param>
    /// <returns></returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        await studentRepository.DeleteAsync(id);

        return NoContent();
    }

    /// <summary>
    /// Загрузить аватар студента
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost("avatar")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> UploadAvatar([FromForm] UploadAvatarRequest request)
    {
        var studentId = HttpContext.TryGetUserId();

        var student = await studentRepository.GetByIdAsync(studentId);

        if (request.Avatar.Length == 0)
            return BadRequest("Файл не передан");

        // Папка для аватаров
        var avatarsFolder = Path.Combine("Uploads", "avatars");

        if (!Directory.Exists(avatarsFolder))
            Directory.CreateDirectory(avatarsFolder);

        // Генерируем уникальное имя файла
        var fileExtension = Path.GetExtension(request.Avatar.FileName);
        var oldFileName = Path.GetFileNameWithoutExtension(request.Avatar.FileName);
        var fileName = $"{oldFileName}_{Guid.NewGuid()}{fileExtension}";

        var filePath = Path.Combine(avatarsFolder, fileName);

        // Сохраняем файл
        await using var stream = new FileStream(filePath, FileMode.Create);
        await request.Avatar.CopyToAsync(stream);

        student.AvatarPath = $"/uploads/avatars/{fileName}";

        await studentRepository.UpdateAvatarAsync(student);

        return Ok(new
        {
            avatarUrl = student.AvatarPath
        });
    }
}