using EFCoreDemo.Domian.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreDemo.Application.DTOs
{
    public class EmployeeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

       

        public int DepartmentId {  get; set; }

        public string DepartmentName {  get; set; }
    }
}
