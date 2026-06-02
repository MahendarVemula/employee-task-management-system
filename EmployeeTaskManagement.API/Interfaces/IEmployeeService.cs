using EmployeeTaskManagement.API.DTOs;

namespace EmployeeTaskManagement.API.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeResponseDto>> GetAllAsync();
        Task<EmployeeResponseDto?> GetByIdAsync(int id);
        Task<EmployeeResponseDto> CreateAsync(EmployeeCreateDto dto);
        Task<bool> UpdateAsync(int id, EmployeeCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
