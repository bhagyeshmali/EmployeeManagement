using EmployeeManagement.Models;
using EmployeeManagement.Repositories;

namespace EmployeeManagement.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<User> CreateUserAsync(
            string username,
            string password,
            string role)
        {
            var existingUser =
                await _repository.GetByUsernameAsync(username);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Username already exists.");
            }

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            };

            return await _repository.AddAsync(user);
        }

        public async Task<User?> ValidateUserAsync(
            string username,
            string password)
        {
            var user =
                await _repository.GetByUsernameAsync(username);

            if (user == null)
            {
                return null;
            }

            var validPassword =
                BCrypt.Net.BCrypt.Verify(
                    password,
                    user.PasswordHash);

            return validPassword ? user : null;
        }
    }
}