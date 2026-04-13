using Domain.Models;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByEmailOrUserNameAsync(string identifier);
        Task<IEnumerable<User>> GetUsersByRoleAsync(Domain.Enums.UserRole role);
        Task AddAsync(User user);
        void Update(User user);
        Task SaveChangesAsync();
    }
}