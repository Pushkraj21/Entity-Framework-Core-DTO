using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Domian.Entities;


namespace EFCoreDemo.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeDTO>> GetAllAsync();
        Task<EmployeeDTO> GetByIdAsync(int id);
        Task AddAsync (EmployeeRequestDTO employeeRequestDTO);
    }
}
