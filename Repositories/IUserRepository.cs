using EmployeeManagement.Models;

namespace EmployeeManagement.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);

        Task<User> AddAsync(User user);
    }
}
