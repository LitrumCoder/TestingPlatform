using TestingPlatform.Models;

namespace TestingPlatform.Application.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetById(int id);
    }
}
