using Demo.BusinessLogic.DataTransferObjects.DepartmentDto;
using Demo.BusinessLogic.DataTransferObjects.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.InterFaces
{
    public interface IEmployeeService
    {
        IEnumerable<EmployeeDto> GetAllEmployees();
        EmployeeDetailsDto GetEmployeeById(int id);
        int CreatedEmployee(CreatedEmployeeDto createEmployeeDto);
        int UpdateEmployee(UpdatedEmployeeDto updateEmployeeDto);
        bool DeleteEmployee(int id);

    }
}
