using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Models;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public GroupRepository(AppDbContext appDbContext, IMapper mapper)
        {
            _db = appDbContext;
            _mapper = mapper;
        }

        public List<GroupDto> GetAll()
        {
            var groups = _db.Groups
                .Include(g => g.Project)
                .Include(g => g.Direction)
                .Include(g => g.Course)
                .AsNoTracking()
                .ToList();

            return _mapper.Map<List<GroupDto>>(groups);
        }

        public GroupDto? GetById(int id)
        {
            var group = _db.Groups
                .Include(g => g.Project)
                .Include(g => g.Course)
                .Include(g => g.Direction)
                .AsNoTracking()
                .FirstOrDefault(g => g.Id == id);

            return group == null ? null : _mapper.Map<GroupDto>(group);
        }

        public int Create(GroupDto groupDto)
        {
            var group = _mapper.Map<Group>(groupDto);

            if (groupDto.Direction != null)
                group.DirectionId = groupDto.Direction.Id;
            if (groupDto.Course != null)
                group.CourseId = groupDto.Course.Id;
            if (groupDto.Project != null)
                group.ProjectId = groupDto.Project.Id;

            var entry = _db.Groups.Add(group);
            _db.SaveChanges();
            return entry.Entity.Id;
        }

        public void Update(GroupDto groupDto)
        {
            var group = _db.Groups.FirstOrDefault(g => g.Id == groupDto.Id);
            if (group == null) throw new KeyNotFoundException("Group not found");

            group.Name = groupDto.Name;
            if (groupDto.Direction != null) group.DirectionId = groupDto.Direction.Id;
            if (groupDto.Course != null) group.CourseId = groupDto.Course.Id;
            if (groupDto.Project != null) group.ProjectId = groupDto.Project.Id;

            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var group = _db.Groups.FirstOrDefault(g => g.Id == id);
            if (group == null) return;
            _db.Groups.Remove(group);
            _db.SaveChanges();
        }
    }
}