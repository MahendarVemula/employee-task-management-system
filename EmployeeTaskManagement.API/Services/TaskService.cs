using EmployeeTaskManagement.API.DTOs;
using EmployeeTaskManagement.API.Interfaces;
using EmployeeTaskManagement.API.Models;

namespace EmployeeTaskManagement.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TaskResponseDto>> GetAllAsync()
        {
            var tasks = await _repository.GetAllAsync();

            return tasks.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                EmployeeId = t.EmployeeId
            }).ToList();
        }

        public async Task<TaskResponseDto?> GetByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
                return null;

            return new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate,
                EmployeeId = task.EmployeeId
            };
        }

        public async Task<TaskResponseDto> CreateAsync(TaskCreateDto dto)
        {
            var task = new EmployeeTask
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                EmployeeId = dto.EmployeeId
            };

            var createdTask = await _repository.CreateAsync(task);

            return new TaskResponseDto
            {
                Id = createdTask.Id,
                Title = createdTask.Title,
                Description = createdTask.Description,
                Status = createdTask.Status,
                Priority = createdTask.Priority,
                DueDate = createdTask.DueDate,
                EmployeeId = createdTask.EmployeeId
            };
        }

        public async Task<bool> UpdateAsync(int id, TaskCreateDto dto)
        {
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
                return false;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;
            task.Priority = dto.Priority;
            task.DueDate = dto.DueDate;
            task.EmployeeId = dto.EmployeeId;

            return await _repository.UpdateAsync(task);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
        public async Task<List<TaskResponseDto>> GetByEmployeeIdAsync(int employeeId)
        {
            var tasks = await _repository.GetByEmployeeIdAsync(employeeId);

            return tasks.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                EmployeeId = t.EmployeeId
            }).ToList();
        }
    }
}
