using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces
{
    public interface ITestRepository
    {
        /// <summary>
        /// Получить все тесты.
        /// </summary>
        /// <param name="isPublic">Опубликован ли тест</param>
        /// <param name="groupIds">Идентификаторы групп</param>
        /// <param name="studentIds">Идентификаторы студентов</param>
        /// <param name="sortBy">Поле для сортировки (например, "Title" или "PublishedAt")</param>
        /// <param name="sortDescending">Направление сортировки (true -- по убыванию)</param>
        /// <param name="pageNumber">Номер страницы (начинается с 1)</param>
        /// <param name="pageSize">Размер страницы</param>
        /// <returns>Массив тестов.</returns>
        Task<IEnumerable<TestDto>> GetAllAsync(
            bool? isPublic = null,
            List<int>? groupIds = null,
            List<int>? studentIds = null,
            string? sortBy = null,
            bool sortDescending = true,
            int pageNumber = 1,
            int pageSize = 10
        );

        /// <summary>
        /// Получить все тесты для студента.
        /// </summary>
        /// <param name="studentId">Идентификатор студента</param>
        /// <returns></returns>
        Task<IEnumerable<TestDto>> GetAllForStudentAsync(int studentId);

        /// <summary>
        /// Получить тест по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор теста.</param>
        /// <returns>Тест.</returns>
        Task<TestDto> GetByIdAsync(int id);

        /// <summary>
        /// Создать новый тест.
        /// </summary>
        /// <param name="testDto">Модель создания нового теста.</param>
        /// <returns>Идентификатор нового теста.</returns>
        Task<int> CreateAsync(TestDto testDto);

        /// <summary>
        /// Обновить информацию о тесте.
        /// </summary>
        /// <param name="testDto">Модель обновления теста.</param>
        Task UpdateAsync(TestDto testDto);

        /// <summary>
        /// Удалить курс.
        /// </summary>
        /// <param name="id">Идентификатор теста.</param>
        Task DeleteAsync(int id);
    }
}