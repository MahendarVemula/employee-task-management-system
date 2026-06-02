using EmployeeTaskManagement.API.DTOs;
using EmployeeTaskManagement.API.Interfaces;
using EmployeeTaskManagement.API.Models;

namespace EmployeeTaskManagement.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmployeeResponseDto>> GetAllAsync()
        {
            var employees = await _repository.GetAllAsync();

            return employees.Select(e => new EmployeeResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Department = e.Department
            }).ToList();
        }
        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
                return null;

            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department
            };
        }
        public async Task<EmployeeResponseDto> CreateAsync(EmployeeCreateDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department
            };

            var createdEmployee = await _repository.CreateAsync(employee);

            return new EmployeeResponseDto
            {
                Id = createdEmployee.Id,
                Name = createdEmployee.Name,
                Email = createdEmployee.Email,
                Department = createdEmployee.Department
            };
        }
        public async Task<bool> UpdateAsync(int id, EmployeeCreateDto dto)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
                return false;

            employee.Name = dto.Name;
            employee.Email = dto.Email;
            employee.Department = dto.Department;

            return await _repository.UpdateAsync(employee);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
