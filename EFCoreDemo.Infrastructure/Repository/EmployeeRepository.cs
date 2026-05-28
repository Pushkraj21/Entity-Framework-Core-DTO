using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Application.Interfaces;
using EFCoreDemo.Domian.Entities;
using EFCoreDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EFCoreDemo.Infrastructure.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeDTO>> GetAllAsync()
        {
            var employee= await _context.Employees
                    .Include(e=>e.Department)
                    .ToListAsync();

            return employee.Select(e => new EmployeeDTO
            {
                Id = e.Id,
                Name = e.Name,
                DepartmentId=e.DepartmentId,
                DepartmentName=e.Department.Name

            }).ToList();

        }


        public async Task<EmployeeDTO>GetByIdAsync(int id)
        {

            var employee= await _context.Employees
                                .Include(e => e.Department)
                                .FirstOrDefaultAsync(e => e.Id == id);


            if (employee == null)
                return null;

            return new EmployeeDTO
            {
                Id = employee.Id,
                Name = employee.Name,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department.Name
            };
        }

        public async Task AddAsync(EmployeeRequestDTO employeeRequestDTO)
        {
            var employee = new Employee()
            {
                Id= employeeRequestDTO.Id,
                Name= employeeRequestDTO.Name,
                Password= employeeRequestDTO.Password,
                DepartmentId = employeeRequestDTO.DepartmentId,
                
            };
            
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }
    }
}
