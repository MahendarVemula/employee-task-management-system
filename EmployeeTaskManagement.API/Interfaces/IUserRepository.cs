using EmployeeTaskManagement.API.Models;

namespace EmployeeTaskManagement.API.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> CreateAsync(User user);
    }
}
