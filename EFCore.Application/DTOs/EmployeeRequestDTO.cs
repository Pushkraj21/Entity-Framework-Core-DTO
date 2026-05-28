using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreDemo.Application.DTOs
{
    public class EmployeeRequestDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Password { get; set; }

        public int DepartmentId { get; set; }
    }
}
