using EmployeeTaskManagement.API.DTOs;

namespace EmployeeTaskManagement.API.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskResponseDto>> GetAllAsync();
        Task<TaskResponseDto?> GetByIdAsync(int id);
        Task<TaskResponseDto> CreateAsync(TaskCreateDto dto);
        Task<bool> UpdateAsync(int id, TaskCreateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<List<TaskResponseDto>> GetByEmployeeIdAsync(int employeeId);
    }
}
