using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Exceptions;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class TestRepository(AppDbContext appDbContext, IMapper mapper) : ITestRepository
    {
        public async Task<IEnumerable<TestDto>> GetAllAsync(
            bool? isPublic = null,
            List<int>? groupIds = null,
            List<int>? studentIds = null,
            string? sortBy = null,
            bool sortDescending = true,
            int pageNumber = 1,
            int pageSize = 10
        )
        {
            await RefreshPublicationStatusesAsync();

            // Базовый запрос к таблице тестов
            var tests = appDbContext.Tests
                .AsNoTracking()
                .AsQueryable();

            // Фильтруем по публичности, если передан параметр
            if (isPublic is not null)
                tests = tests.Where(t => t.IsPublic == isPublic);

            // Фильтруем по группам, если передан список groupIds
            if (groupIds != null && groupIds.Any())
                tests = tests.Where(t => t.Groups.Any(g => groupIds.Contains(g.Id)));

            // Фильтруем по студентам, если передан список studentIds
            if (studentIds != null && studentIds.Any())
                tests = tests.Where(t => t.Students.Any(s => studentIds.Contains(s.Id)));

            // Сортировка по выбранному полю
            tests = sortBy?.ToLower() switch
            {
                "title" => sortDescending ? tests.OrderByDescending(t => t.Title) : tests.OrderBy(t => t.Title),
                "publishedat" => sortDescending ? tests.OrderByDescending(t => t.PublishedAt) : tests.OrderBy(t => t.PublishedAt),
                _ => tests.OrderByDescending(t => t.PublishedAt).ThenBy(t => t.Title)
            };

            // Пропускаем элементы до нужной страницы и берём pageSize элементов
            tests = tests
                .Skip((pageNumber - 1) * pageSize) // сколько элементов пропустить
                .Take(pageSize); // сколько элементов взять

            // Выполняем запрос к базе данных
            var result = await tests.ToListAsync();

            return mapper.Map<IEnumerable<TestDto>>(result);
        }

        public async Task<IEnumerable<TestDto>> GetAllForStudentAsync(int studentId)
        {
            await RefreshPublicationStatusesAsync();

            var tests = await appDbContext.Tests
                .Where(t => t.IsPublic)
                .Where(t => t.Students.Any(s => s.Id == studentId)
                            || t.Courses.Any(c => c.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                            || t.Projects.Any(c => c.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                            || t.Directions.Any(c => c.Groups.Any(g => g.Students.Any(s => s.Id == studentId))))
                .ToListAsync();

            return mapper.Map<IEnumerable<TestDto>>(tests);
        }

        public async Task<TestDto> GetByIdAsync(int id)
        {
            var test = await appDbContext.Tests
                // Include - подгружаем связанные коллекции.
                .Include(test => test.Directions)
                .Include(test => test.Courses)
                .Include(test => test.Groups)
                .Include(test => test.Projects)
                .Include(test => test.Students)
                    // ThenInclude - используется для подгрузки вложенных связей.
                    // Здесь для каждого студента загружается его связанный объект User.
                    .ThenInclude(student => student.User)

                // AsNoTracking - отключаем отслеживание изменений, так как данные нужны только для чтения.
                // Это повышает производительность и снижает нагрузку на контекст.
                .AsNoTracking()

                // FirstOrDefaultAsync -- выполняет запрос и возвращает первый найденный тест с указанным Id.
                // Если тест не найден -- возвращает null (а не выбрасывает исключение).
                .FirstOrDefaultAsync(test => test.Id == id);

            if (test == null)
            {
                throw new EntityNotFoundException("Тест не найден.");
            }

            return mapper.Map<TestDto>(test);
        }

        public async Task<int> CreateAsync(TestDto testDto)
        {
            var test = mapper.Map<Test>(testDto);

            // Добавляем тест в контекст базы данных.
            // AddAsync() подготавливает тест к сохранению, но сам запрос ещё не выполняется.
            var testId = await appDbContext.AddAsync(test);

            await UpdateMembersTest(test, testDto);

            // Сохраняем все изменения в базе данных.
            await appDbContext.SaveChangesAsync();

            return testId.Entity.Id;
        }

        public async Task UpdateAsync(TestDto testDto)
        {
            // Пытаемся найти тест по его идентификатору.
            // FirstOrDefaultAsync -- возвращает первый найденный объект или null, если такого нет.
            var test = await appDbContext.Tests.FirstOrDefaultAsync(test => test.Id == testDto.Id);

            // Проверяем, найден ли тест в базе.
            // Если нет -- выбрасываем исключение, чтобы сообщить об ошибке.
            if (test == null)
            {
                throw new EntityNotFoundException("Тест не найден.");
            }

            // Обновляем свойства теста новыми значениями из DTO.
            // Здесь присваиваются только простые поля (без навигационных свойств).
            test.Title = testDto.Title;
            test.Description = testDto.Description;
            test.IsRepeatable = testDto.IsRepeatable;
            test.Type = testDto.Type;
            test.PublishedAt = testDto.PublishedAt;
            test.Deadline = testDto.Deadline;
            test.DurationMinutes = testDto.DurationMinutes;
            test.IsPublic = testDto.IsPublic;
            test.PassingScore = testDto.PassingScore;
            test.MaxAttempts = testDto.MaxAttempts;

            await UpdateMembersTest(test, testDto);

            // Сохраняем изменения в базе данных.
            // EF Core отслеживает объект test, поэтому достаточно вызвать SaveChangesAsync --
            // EF сам сформирует SQL-запрос UPDATE только для измененных полей.
            await appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            // Пытаемся найти тест по переданному идентификатору.
            // FirstOrDefaultAsync -- выполняет SQL-запрос SELECT с фильтром WHERE Id = id
            // и возвращает найденный объект или null, если запись отсутствует.
            var test = await appDbContext.Tests.FirstOrDefaultAsync(test => test.Id == id);

            // Проверяем, найден ли тест.
            // Если объект не найден, выбрасываем исключение с сообщением.
            if (test == null)
            {
                throw new EntityNotFoundException("Тест не найден.");
            }

            // Помечаем объект для удаления.
            // Remove() не выполняет SQL-запрос сразу -- он только сообщает EF Core,
            // что данный объект должен быть удален при следующем сохранении.
            appDbContext.Tests.Remove(test);

            // Сохраняем изменения в базе.
            // EF Core выполнит SQL-запрос DELETE для указанной записи.
            await appDbContext.SaveChangesAsync();
        }

        private async Task UpdateMembersTest(Test test, TestDto testDto)
        {
            // Получаем идентификаторы связанных сущностей из DTO.
            // Select -- выбираем Id, Where -- фильтруем только положительные, Distinct -- убираем дубли.
            // Если коллекция отсутствует, возвращаем пустый массив (Array.Empty<int>()).
            var studentIds = testDto.Students?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var groupIds = testDto.Groups?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var courseIds = testDto.Courses?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var directionIds = testDto.Directions?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var projectIds = testDto.Projects?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();

            // Если сущность Test не отслеживается контекстом (Detached),
            // прикрепляем её вручную, чтобы EF Core мог работать с навигационными свойствами.
            if (appDbContext.Entry(test).State == EntityState.Detached)
                appDbContext.Attach(test);

            // === Работа со студентами ===
            // Загружаем коллекцию Students, очищаем текущие связи и добавляем новые.
            await appDbContext.Entry(test).Collection(t => t.Students).LoadAsync();
            test.Students.Clear();
            if (studentIds.Length > 0)
            {
                // Загружаем студентов по их Id (WHERE Id IN (...))
                var students = await appDbContext.Students
                    .Where(s => studentIds.Contains(s.Id))
                    .ToListAsync();
                // Добавляем студентов к тесту.
                foreach (var s in students)
                    test.Students.Add(s);
            }

            // === Работа с группами ===
            await appDbContext.Entry(test).Collection(t => t.Groups).LoadAsync();
            test.Groups.Clear();
            if (groupIds.Length > 0)
            {
                var groups = await appDbContext.Groups
                    .Where(g => groupIds.Contains(g.Id))
                    .ToListAsync();
                foreach (var g in groups)
                    test.Groups.Add(g);
            }

            // === Работа с курсами ===
            await appDbContext.Entry(test).Collection(t => t.Courses).LoadAsync();
            test.Courses.Clear();
            if (courseIds.Length > 0)
            {
                var courses = await appDbContext.Courses
                    .Where(c => courseIds.Contains(c.Id))
                    .ToListAsync();
                foreach (var c in courses)
                    test.Courses.Add(c);
            }

            // === Работа с направлениями ===
            await appDbContext.Entry(test).Collection(t => t.Directions).LoadAsync();
            test.Directions.Clear();
            if (directionIds.Length > 0)
            {
                var directions = await appDbContext.Directions
                    .Where(d => directionIds.Contains(d.Id))
                    .ToListAsync();
                foreach (var d in directions)
                    test.Directions.Add(d);
            }

            // === Работа с проектами ===
            await appDbContext.Entry(test).Collection(t => t.Projects).LoadAsync();
            test.Projects.Clear();
            if (projectIds.Length > 0)
            {
                var projects = await appDbContext.Projects
                    .Where(p => projectIds.Contains(p.Id))
                    .ToListAsync();
                foreach (var p in projects)
                    test.Projects.Add(p);
            }
        }

        private async Task RefreshPublicationStatusesAsync()
        {
            // Получаем текущее время в формате UTC (универсальное время).
            // Оно используется для проверки времени публикации и дедлайна.
            var now = DateTimeOffset.UtcNow;

            // === 1) Опубликовать всё, что должно стать публичным ===
            // Загружаем из базы тесты, которые пока не опубликованы (IsPublic == false),
            // но имеют время публикации (PublishedAt) или дедлайн (Deadline).
            var publishCandidates = await appDbContext.Tests
                .AsNoTracking() // отключаем отслеживание, т.к. данные только читаются
                .Where(t => !t.IsPublic && (t.PublishedAt != null || t.Deadline != null))
                // Выбираем только нужные поля, чтобы не грузить весь объект.
                .Select(t => new { t.Id, t.PublishedAt, t.Deadline })
                .ToListAsync();

            // Отбираем Id тех тестов, которые нужно сделать публичными:
            // - У теста есть дата публикации (PublishedAt)
            // - Дата публикации уже наступила (<= now)
            // - Дедлайн отсутствует или ещё не наступил
            var toPublishIds = publishCandidates
                .Where(x => x.PublishedAt != null
                            && x.PublishedAt <= now
                            && (x.Deadline == null || x.Deadline > now))
                .Select(x => x.Id)
                .ToList();

            // Если есть такие тесты -- обновляем их свойство IsPublic = true.
            // ExecuteUpdateAsync -- выполняет массовое обновление напрямую в БД (без загрузки объектов в память).
            if (toPublishIds.Count > 0)
                await appDbContext.Tests
                    .Where(t => toPublishIds.Contains(t.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsPublic, true));

            // === 2) Снять с публикации, если не задана дата или дедлайн истёк ===
            // Загружаем тесты, которые сейчас публичные,
            // но у них нет даты публикации (PublishedAt == null)
            // или есть дедлайн (Deadline != null).
            var unpublishCandidates = await appDbContext.Tests
                .AsNoTracking()
                .Where(t => t.IsPublic && (t.PublishedAt == null || t.Deadline != null))
                .Select(t => new { t.Id, t.PublishedAt, t.Deadline })
                .ToListAsync();

            // Отбираем Id тех тестов, которые нужно снять с публикации:
            // - Нет даты публикации (PublishedAt == null)
            // - Или дедлайн задан и уже наступил (Deadline <= now)
            var toUnpublishIds = unpublishCandidates
                .Where(x => x.PublishedAt == null
                            || (x.Deadline != null && x.Deadline <= now))
                .Select(x => x.Id)
                .ToList();

            // Если есть тесты, которые нужно скрыть -- обновляем свойство IsPublic = false.
            if (toUnpublishIds.Count > 0)
                await appDbContext.Tests
                    .Where(t => toUnpublishIds.Contains(t.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsPublic, false));
        }
    }
}
