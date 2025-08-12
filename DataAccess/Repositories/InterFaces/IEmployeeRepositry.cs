using Demo.DataAccess.Models;
using Demo.DataAccess.Models.EmployeeModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Repositories.InterFaces
{
    public interface IEmployeeRepositry : IGenericRepositry<Employee>
    {
       
    }
}
