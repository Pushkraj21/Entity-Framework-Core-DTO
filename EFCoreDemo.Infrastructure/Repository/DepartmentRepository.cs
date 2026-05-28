using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Application.Interfaces;
using EFCoreDemo.Domian.Entities;
using EFCoreDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace EFCoreDemo.Infrastructure.Repository
{
    public class DepartmentRepository: IDepartmentRepository
    {
        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentDTO>> GetAllAsync()
        {
            var department= await _context.Departments
                        .Include(d=>d.Employees)
                        .ToListAsync();

            return department.Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Employees = d.Employees.Select(e => new EmployeeDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = d.Name
                }).ToList()
            }).ToList();
        }

        public async Task<DepartmentDTO> GetByIdAsync(int id)
        {
            var department= await _context.Departments
                        .Include(d=>d.Employees)
                        .FirstOrDefaultAsync(e => e.Id == id);

            if (department == null)
            {
                return null;
            }

            return new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
                Employees = department.Employees.Select(e => new EmployeeDTO
                {
                    Id = e.Id,
                    Name = e.Name,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = department.Name
                }).ToList()

            };
        }

        public async Task AddAsync(DepartmentRequestDTO departmentRequestDTO)
        {
            var department = new Department()
            {
                Id = departmentRequestDTO.Id,
                Name = departmentRequestDTO.Name,
            };


            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
        }
    }
}
