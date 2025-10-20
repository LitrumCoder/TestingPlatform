using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Models;

namespace TestingPlatform.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext appDbContext)
        {
            _db = appDbContext;
        }

        public List<User> GetAll()
        {
            return _db.Users.AsNoTracking().ToList();
        }

        public User GetById(int id)
        {
            var user = _db.Users
                .AsNoTracking()
                .FirstOrDefault(u => u.Id == id);
            if (user == null)
                throw new KeyNotFoundException("User not found");
            return user;
        }
    }
}
