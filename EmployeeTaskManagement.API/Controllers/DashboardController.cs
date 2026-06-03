using EmployeeTaskManagement.API.Data;
using EmployeeTaskManagement.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeTaskManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetDashboard()
        {
            var dashboard = new DashboardDto
            {
                TotalEmployees = _context.Employees.Count(),

                TotalTasks = _context.EmployeeTasks.Count(),

                CompletedTasks = _context.EmployeeTasks
                    .Count(x => x.Status == "Completed"),

                PendingTasks = _context.EmployeeTasks
                    .Count(x => x.Status != "Completed")
            };

            return Ok(dashboard);
        }
    }
}
