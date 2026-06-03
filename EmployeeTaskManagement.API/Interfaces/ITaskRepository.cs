using EmployeeTaskManagement.API.Models;

namespace EmployeeTaskManagement.API.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<EmployeeTask>> GetAllAsync();
        Task<EmployeeTask?> GetByIdAsync(int id);
        Task<EmployeeTask> CreateAsync(EmployeeTask task);
        Task<bool> UpdateAsync(EmployeeTask task);
        Task<bool> DeleteAsync(int id);
        Task<List<EmployeeTask>> GetByEmployeeIdAsync(int employeeId);
    }
}
