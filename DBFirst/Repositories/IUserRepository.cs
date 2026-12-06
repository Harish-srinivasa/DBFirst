using DBFirst.Models;

namespace DBFirst.Repositories
{
    public interface IUserRepository
    {
        bool Register(User user);

        User? GetByEmail(string email);
    }
}