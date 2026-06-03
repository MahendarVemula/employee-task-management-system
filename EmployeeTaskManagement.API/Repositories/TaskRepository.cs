using EmployeeTaskManagement.API.Data;
using EmployeeTaskManagement.API.Interfaces;
using EmployeeTaskManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeTaskManagement.API.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeTask>> GetAllAsync()
        {
            return await _context.EmployeeTasks.ToListAsync();
        }

        public async Task<EmployeeTask?> GetByIdAsync(int id)
        {
            return await _context.EmployeeTasks.FindAsync(id);
        }

        public async Task<EmployeeTask> CreateAsync(EmployeeTask task)
        {
            _context.EmployeeTasks.Add(task);
            await _context.SaveChangesAsync();

            return task;
        }
        public async Task<bool> UpdateAsync(EmployeeTask task)
        {
            _context.EmployeeTasks.Update(task);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.EmployeeTasks.FindAsync(id);

            if (employee == null)
                return false;

            _context.EmployeeTasks.Remove(employee);

            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<List<EmployeeTask>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.EmployeeTasks
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();
        }
    }
}
