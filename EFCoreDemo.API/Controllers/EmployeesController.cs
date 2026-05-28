using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Application.Services;
using EFCoreDemo.Domian.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreDemo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeesController(EmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllEmployeeAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _service.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult>Create(EmployeeRequestDTO employeeRequestDTO)
        {
            await _service.AddEmployeeAsync(employeeRequestDTO);
            return Ok("employee created succesfully");
        }
    }
}
