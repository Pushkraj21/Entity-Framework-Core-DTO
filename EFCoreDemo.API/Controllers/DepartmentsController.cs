
using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Application.Services;
using EFCoreDemo.Domian.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EFCoreDemo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {

        private readonly DepartmentService _service;

        public DepartmentsController(DepartmentService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments=await _service.GetAllDepartmentsAsync();
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var department = await _service.GetByIdAsync(id);
            return Ok(department);
        }

        [HttpPost]
        public async Task<IActionResult>Create(DepartmentRequestDTO departmentRequestDTO)
        {
            await _service.AddDepartment(departmentRequestDTO);

            return Ok("department created successfully");

        }
    }
}
