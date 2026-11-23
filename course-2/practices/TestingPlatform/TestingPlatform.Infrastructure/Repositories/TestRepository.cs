using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Data;
using TestingPlatform.Infrastructure.Exceptions;
using TestingPlatform.Models;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class TestRepository(AppDbContext appDbContext, IMapper mapper) : ITestRepository
    {
        // Шаг 3: Получение всех тестов с фильтрацией
        public async Task<IEnumerable<TestDto>> GetAllAsync(bool? isPublic, List<int> groupIds, List<int> studentIds)
        {
            // Сначала обновляем статусы в БД
            await RefreshPublicationStatusesAsync();

            var tests = appDbContext.Tests
                .OrderByDescending(t => t.PublishedAt)
                .ThenBy(t => t.Title)
                .AsNoTracking()
                .AsQueryable();

            if (isPublic is not null)
                tests = tests.Where(t => t.IsPublic == isPublic);

            if (groupIds != null && groupIds.Any())
                tests = tests.Where(t => t.Groups.Any(g => groupIds.Contains(g.Id)));

            if (studentIds != null && studentIds.Any())
                tests = tests.Where(t => t.Students.Any(s => studentIds.Contains(s.Id)));

            var result = await tests.ToListAsync();
            return mapper.Map<IEnumerable<TestDto>>(result);
        }

        // Шаг 4: Получение тестов для конкретного студента
        public async Task<IEnumerable<TestDto>> GetAllForStudent(int studentId)
        {
            // Сначала обновляем статусы в БД
            await RefreshPublicationStatusesAsync();

            var tests = await appDbContext.Tests
                .Where(t => t.IsPublic)
                .Where(t =>
                    t.Students.Any(s => s.Id == studentId)
                    || t.Courses.Any(c => c.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                    || t.Projects.Any(p => p.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                    || t.Directions.Any(d => d.Groups.Any(g => g.Students.Any(s => s.Id == studentId)))
                )
                .AsNoTracking() // Добавил для производительности
                .ToListAsync();

            return mapper.Map<IEnumerable<TestDto>>(tests);
        }

        // Шаг 6: Получение теста по Id со всеми связями
        public async Task<TestDto> GetByIdAsync(int id)
        {
            // Сначала обновляем статусы в БД
            await RefreshPublicationStatusesAsync();

            var test = await appDbContext.Tests
                .Include(t => t.Directions)
                .Include(t => t.Courses)
                .Include(t => t.Groups)
                .Include(t => t.Projects)
                .Include(t => t.Students)
                    .ThenInclude(s => s.User) // Подгружаем пользователя для студентов
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test == null)
                throw new EntityNotFoundException("Тест не найден.");

            return mapper.Map<TestDto>(test);
        }
        public async Task<int> CreateAsync(TestDto testDto)
        {
            var test = mapper.Map<Test>(testDto);

            // AddAsync подготавливает объект к сохранению (генерирует ID при сохранении)
            var createdEntity = await appDbContext.Tests.AddAsync(test);

            // Связываем тест со студентами, группами и т.д.
            await UpdateMembersTest(test, testDto);

            // Фиксируем изменения в БД
            await appDbContext.SaveChangesAsync();

            return createdEntity.Entity.Id;
        }

        // Шаг 8: Обновление теста
        public async Task UpdateAsync(TestDto testDto)
        {
            var test = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == testDto.Id);
            if (test is null)
            {
                throw new Exception("Тест не найден.");
            }

            // Обновляем простые поля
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

            // Обновляем связи
            await UpdateMembersTest(test, testDto);

            await appDbContext.SaveChangesAsync();
        }

        // Шаг 9: Удаление теста
        public async Task DeleteAsync(int id)
        {
            var test = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == id);

            if (test is null)
                throw new EntityNotFoundException("Тест не найден.");

            appDbContext.Tests.Remove(test);
            await appDbContext.SaveChangesAsync();
        }

        // Шаг 10: Получение последних N тестов
        public async Task<IEnumerable<TestDto>> GetTopRecentAsync(int count = 5)
        {
            // Сначала обновляем статусы в БД
            await RefreshPublicationStatusesAsync();

            var tests = await appDbContext.Tests
                .AsNoTracking() // Только чтение, ускоряет работу
                .OrderByDescending(t => t.PublishedAt) // Сортировка по дате (новые сверху)
                .ThenByDescending(t => t.Id) // Если даты совпадают, сортируем по ID
                .Take(count) // Берем только первые N записей (LIMIT)
                .ToListAsync();

            return mapper.Map<IEnumerable<TestDto>>(tests);
        }

        public async Task<IEnumerable<object>> GetTestCountByTypeAsync()
        {
            return await appDbContext.Tests
                .AsNoTracking()
                .GroupBy(t => t.Type)        // Группируем по типу
                .Select(g => new             // Проекция каждой группы
                {
                    Type = g.Key,            // Ключ группы (сам тип)
                    Count = g.Count()        // Количество элементов в группе
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetCourseStatsAsync()
        {
            return await appDbContext.Courses
                .AsNoTracking()
                .Select(c => new
                {
                    Course = c.Name,
                    // (double?) нужно, чтобы Average не упал, если в базе null
                    AvgDuration = c.Tests.Average(t => (double?)t.DurationMinutes) ?? 0,
                    AvgPassingScore = c.Tests.Average(t => (double?)t.PassingScore) ?? 0
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetDirectionAveragesAsync()
        {
            return await appDbContext.Directions
                .AsNoTracking()
                .Select(d => new
                {
                    Direction = d.Name,
                    AvgPassingScore = d.Tests.Average(t => (double?)t.PassingScore) ?? 0,
                    AvgDuration = d.Tests.Average(t => (double?)t.DurationMinutes) ?? 0
                })
                .OrderByDescending(x => x.AvgPassingScore) // Сортировка по убыванию
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetTestTimelineByPublicAsync()
        {
            return await appDbContext.Tests
                .AsNoTracking()
                .Where(t => t.PublishedAt != default) // Только тесты с датой публикации
                .GroupBy(t => new                     // Группируем по 3 полям сразу
                {
                    t.IsPublic,
                    Year = t.PublishedAt.Year,
                    Month = t.PublishedAt.Month
                })
                .Select(g => new
                {
                    g.Key.IsPublic,
                    g.Key.Year,
                    g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(x => x.Year)                 // Сначала по годам
                .ThenBy(x => x.Month)                 // Потом по месяцам
                .ThenByDescending(x => x.IsPublic)    // Внутри месяца публичные идут первыми
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetTopGroupsByTestCountAsync(int top = 10)
        {
            return await appDbContext.Tests
                .AsNoTracking()
                // SelectMany: превращает [Тест1(ГруппаA, ГруппаB), Тест2(ГруппаA)] 
                // в плоский список: [{GroupA, Test1}, {GroupB, Test1}, {GroupA, Test2}]
                .SelectMany(t => t.Groups.Select(g => new
                {
                    Group = g.Name,
                    TestId = t.Id
                }))
                .GroupBy(x => x.Group) // Группируем по названию группы
                .Select(g => new
                {
                    Group = g.Key,
                    // Считаем уникальные тесты в этой группе
                    TestCount = g.Select(x => x.TestId).Distinct().Count()
                })
                .OrderByDescending(x => x.TestCount) // Сортируем по количеству
                .Take(top)                           // Берем только Top-N
                .ToListAsync();
        }

        private async Task UpdateMembersTest(Test test, TestDto testDto)
        {
            // Извлекаем ID, фильтруем положительные и убираем дубликаты
            var studentIds = testDto.Students?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var groupIds = testDto.Groups?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var courseIds = testDto.Courses?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var directionIds = testDto.Directions?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();
            var projectIds = testDto.Projects?.Select(x => x.Id).Where(id => id > 0).Distinct().ToArray() ?? Array.Empty<int>();

            // Привязываем объект к контексту, если он не отслеживается
            if (appDbContext.Entry(test).State == EntityState.Detached)
                appDbContext.Attach(test);

            // === Студенты ===
            await appDbContext.Entry(test).Collection(t => t.Students).LoadAsync();
            test.Students.Clear();
            if (studentIds.Length > 0)
            {
                var students = await appDbContext.Students.Where(s => studentIds.Contains(s.Id)).ToListAsync();
                foreach (var s in students) test.Students.Add(s);
            }

            // === Группы ===
            await appDbContext.Entry(test).Collection(t => t.Groups).LoadAsync();
            test.Groups.Clear();
            if (groupIds.Length > 0)
            {
                var groups = await appDbContext.Groups.Where(g => groupIds.Contains(g.Id)).ToListAsync();
                foreach (var g in groups) test.Groups.Add(g);
            }

            // === Курсы ===
            await appDbContext.Entry(test).Collection(t => t.Courses).LoadAsync();
            test.Courses.Clear();
            if (courseIds.Length > 0)
            {
                var courses = await appDbContext.Courses.Where(c => courseIds.Contains(c.Id)).ToListAsync();
                foreach (var c in courses) test.Courses.Add(c);
            }

            // === Направления ===
            await appDbContext.Entry(test).Collection(t => t.Directions).LoadAsync();
            test.Directions.Clear();
            if (directionIds.Length > 0)
            {
                var directions = await appDbContext.Directions.Where(d => directionIds.Contains(d.Id)).ToListAsync();
                foreach (var d in directions) test.Directions.Add(d);
            }

            // === Проекты ===
            await appDbContext.Entry(test).Collection(t => t.Projects).LoadAsync();
            test.Projects.Clear();
            if (projectIds.Length > 0)
            {
                var projects = await appDbContext.Projects.Where(p => projectIds.Contains(p.Id)).ToListAsync();
                foreach (var p in projects) test.Projects.Add(p);
            }

        }
        private async Task RefreshPublicationStatusesAsync()
        {
            var now = DateTime.UtcNow;
            // ВАЖНО: Если вы на Шаге 0 меняли тип на DateTime, 
            // то используйте DateTime.UtcNow, а не DateTimeOffset.UtcNow!

            // === 1) Публикуем то, что должно стать доступным ===
            var toPublishIds = await appDbContext.Tests
                .Where(t => !t.IsPublic
                            && t.PublishedAt != default(DateTime)
                            && t.PublishedAt <= now
                            && (t.Deadline == default(DateTime) || t.Deadline > now))
                .Select(t => t.Id)
                .ToListAsync();

            if (toPublishIds.Count > 0)
            {
                await appDbContext.Tests
                    .Where(t => toPublishIds.Contains(t.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsPublic, true));
            }

            // === 2) Снимаем с публикации тех, у кого истек дедлайн ===
            var toUnpublishIds = await appDbContext.Tests
                .Where(t => t.IsPublic
                            && (t.PublishedAt == default(DateTime)
                                || (t.Deadline != default(DateTime) && t.Deadline <= now)))
                .Select(t => t.Id)
                .ToListAsync();

            if (toUnpublishIds.Count > 0)
            {
                await appDbContext.Tests
                    .Where(t => toUnpublishIds.Contains(t.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsPublic, false));
            }
        }
    }
}
