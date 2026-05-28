using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Application.Interfaces;
using EFCoreDemo.Domian.Entities;


namespace EFCoreDemo.Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<EmployeeDTO>> GetAllEmployeeAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddEmployeeAsync(EmployeeRequestDTO employeeRequestDTO)
        {
            await _repository.AddAsync(employeeRequestDTO);
        }

    }
}
