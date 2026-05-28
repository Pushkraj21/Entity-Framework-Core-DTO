
using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Domian.Entities;

namespace EFCoreDemo.Application.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<DepartmentDTO>> GetAllAsync();
        Task<DepartmentDTO> GetByIdAsync(int id);
        Task AddAsync(DepartmentRequestDTO departmentRequestDTO);
    }
}
