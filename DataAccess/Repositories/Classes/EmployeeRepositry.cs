using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models;
using Demo.DataAccess.Models.EmployeeModel;
using Demo.DataAccess.Repositories.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Repositories.Classes
{
    public class EmployeeRepositry(ApplicationDbContext dbContext) : GenericRepositry<Employee>(dbContext), IEmployeeRepositry
    {

    
    }
}
