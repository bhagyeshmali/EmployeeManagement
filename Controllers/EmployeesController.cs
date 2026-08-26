using EmployeeManagement.DTOs;
using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(
        IEmployeeService service,
        ILogger<EmployeesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/employees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation(
                "Fetching all employees.");

            var employees = await _service.GetAllAsync();

            var response = new ApiResponse<IEnumerable<Employee>>
            {
                Success = true,
                Message = "Employees retrieved successfully.",
                Data = employees
            };

            return Ok(response);
        }

        // GET: api/employees/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation(
                "Fetching employee with ID: {EmployeeId}",
                id);

            var employee = await _service.GetByIdAsync(id);

            if (employee == null)
            {
                _logger.LogWarning(
                    "Employee with ID {EmployeeId} was not found.",
                    id);

                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee not found.",
                    Data = null
                });
            }

            return Ok(new ApiResponse<Employee>
            {
                Success = true,
                Message = "Employee retrieved successfully.",
                Data = employee
            });
        }

        // POST: api/employees
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
    CreateEmployeeDto dto)
        {
            _logger.LogInformation(
                "Creating employee with email: {Email}",
                dto.Email);

            var employee = await _service.CreateAsync(dto);

            _logger.LogInformation(
                "Employee created successfully with ID: {EmployeeId}",
                employee.Id);

            var response = new ApiResponse<Employee>
            {
                Success = true,
                Message = "Employee created successfully.",
                Data = employee
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                response);
        }

        // PUT: api/employees/1
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
    int id,
    UpdateEmployeeDto dto)
        {
            _logger.LogInformation(
                "Updating employee with ID: {EmployeeId}",
                id);

            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
            {
                _logger.LogWarning(
                    "Employee with ID {EmployeeId} was not found for update.",
                    id);

                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee not found.",
                    Data = null
                });
            }

            _logger.LogInformation(
                "Employee with ID {EmployeeId} updated successfully.",
                id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee updated successfully.",
                Data = null
            });
        }
        // DELETE: api/employees/1
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation(
                "Deleting employee with ID: {EmployeeId}",
                id);

            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                _logger.LogWarning(
                    "Employee with ID {EmployeeId} was not found for deletion.",
                    id);

                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Employee not found.",
                    Data = null
                });
            }

            _logger.LogInformation(
                "Employee with ID {EmployeeId} deleted successfully.",
                id);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Employee deleted successfully.",
                Data = null
            });
        }
    }
}