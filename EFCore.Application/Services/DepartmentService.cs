using EFCoreDemo.Application.DTOs;
using EFCoreDemo.Application.Interfaces;
using EFCoreDemo.Domian.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreDemo.Application.Services
{
    public class DepartmentService
    {
        private readonly IDepartmentRepository _repository;

        public DepartmentService(IDepartmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<DepartmentDTO>GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddDepartment(DepartmentRequestDTO departmentRequestDTO) 
        {
            await _repository.AddAsync(departmentRequestDTO);
        }
    }
}
