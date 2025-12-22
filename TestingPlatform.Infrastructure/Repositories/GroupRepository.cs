using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Infrastructure.Exceptions;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class GroupRepository(AppDbContext appDbContext, IMapper mapper) : IGroupRepository
    {
        public async Task<List<GroupDto>> GetAllAsync()
        {
            var groups = await appDbContext.Groups
                .Include(g => g.Project)
                .Include(g => g.Direction)
                .Include(g => g.Course)
                .Include(g => g.Students)
                .AsNoTracking()
                .ToListAsync();

            return mapper.Map<List<GroupDto>>(groups);
        }

        public async Task<GroupDto> GetByIdAsync(int id)
        {
            var group = await appDbContext.Groups
                .Include(g => g.Project)
                .Include(g => g.Course)
                .Include(g => g.Direction)
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null)
                throw new EntityNotFoundException("Группа не найдена.");

            return mapper.Map<GroupDto>(group);
        }

        public async Task<int> CreateAsync(GroupDto groupDto)
        {
            var direction = await appDbContext.Directions.AnyAsync(d => d.Id == groupDto.Direction.Id);
            var course = await appDbContext.Courses.AnyAsync(c => c.Id == groupDto.Course.Id);
            var project = await appDbContext.Projects.AnyAsync(p => p.Id == groupDto.Project.Id);

            if (!direction || !course || !project)
                throw new ArgumentException("Убедитесь, что DirectionId, CourseId и ProjectId существуют");

            if (groupDto.Students.Any())
            {
                var ids = groupDto.Students.Select(s => s.Id).ToList();
                var students = await appDbContext.Students.Where(s => ids.Contains(s.Id)).ToListAsync();
                if (students.Count != ids.Count)
                    throw new ArgumentException("Некоторые студенты не найдены");

                groupDto.Students = students;
            }

            var group = mapper.Map<Group>(groupDto);

            var groupId = appDbContext.Add(group);
            await appDbContext.SaveChangesAsync();

            return groupId.Entity.Id;
        }

        public async Task UpdateAsync(GroupDto groupDto)
        {
            var exists = await appDbContext.Groups.FirstOrDefaultAsync(g => g.Id == groupDto.Id);
            if (exists == null)
                throw new EntityNotFoundException("Группа не найдена");

            var directionOk = await appDbContext.Directions.AnyAsync(d => d.Id == groupDto.Direction.Id);
            var courseOk = await appDbContext.Courses.AnyAsync(c => c.Id == groupDto.Course.Id);
            var projectOk = await appDbContext.Projects.AnyAsync(p => p.Id == groupDto.Project.Id);

            if (!directionOk || !courseOk || !projectOk)
                throw new ArgumentException("Убедитесь, что DirectionId, CourseId и ProjectId существуют");

            if (groupDto.Students.Any())
            {
                var ids = groupDto.Students.Select(s => s.Id).ToList();
                var students = await appDbContext.Students.Where(s => ids.Contains(s.Id)).ToListAsync();
                if (students.Count != ids.Count)
                    throw new ArgumentException("Некоторые студенты не найдены");

                exists.Students = groupDto.Students;
            }

            exists.Name = groupDto.Name;
            exists.DirectionId = groupDto.Direction.Id;
            exists.CourseId = groupDto.Course.Id;
            exists.ProjectId = groupDto.Project.Id;

            await appDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var group = await appDbContext.Groups.FirstOrDefaultAsync(g => g.Id == id);

            if (group == null)
            {
                throw new EntityNotFoundException("Группа не найдена.");
            }

            appDbContext.Groups.Remove(group);
            await appDbContext.SaveChangesAsync();
        }
    }
}