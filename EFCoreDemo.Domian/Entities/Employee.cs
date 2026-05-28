using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreDemo.Domian.Entities
{
    public class Employee
    {
       public int Id {  get; set; }
       public string Name { get; set; }

       public string Password { get; set; }

        public int DepartmentId {  get; set; }

        public Department Department { get; set; }
    }
}
