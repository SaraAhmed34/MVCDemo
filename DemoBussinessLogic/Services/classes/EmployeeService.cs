using AutoMapper;
using Demo.BusinessLogic.DataTransferObjects.DepartmentDto;
using Demo.BusinessLogic.DataTransferObjects.EmployeeDtos;
using Demo.BusinessLogic.Services.InterFaces;
using Demo.DataAccess.Models.EmployeeModel;
using Demo.DataAccess.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.classes
{
    public class EmployeeService(IEmployeeRepositry _employeeRepositry,IMapper _mapper) : IEmployeeService
    {
        public IEnumerable<EmployeeDto> GetAllEmployees()
        {
            var employees = _employeeRepositry.GetAll();
            {
                #region Auto Mapping
                var employeeDto = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
                return employeeDto;
                #endregion

                #region manual mapping
                //Name = E.Name,
                //Age = E.Age,
                //IsActive = E.IsActive,
                //Email = E.Email,
                //Id = E.Id,
                //Salary = E.Salary,
                //EmployeeType = E.EmployeeType.ToString(),
                //Gender = E.Gender.ToString(), 
                #endregion
            };
            
        }


        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var employess =_employeeRepositry.GetById(id);
            if (employess is null) return null;
                var empDetailsDto = _mapper.Map<Employee,EmployeeDetailsDto> (employess);
            return empDetailsDto;
                #region manual mapping 
                //Address = employess.Address,
                //Age = employess.Age,
                //IsActive = employess.IsActive,
                //CreatedBy = 1,
                //CreatedOn = employess.CreadedOn,
                //Email = employess.Email,
                //Id = employess.Id,
                //Salary = employess.Salary,
                //EmployeeType = employess.EmployeeType.ToString(),
                //Gender = employess.Gender.ToString(),
                //HiringDate = DateOnly.FromDateTime(employess.HiringDate),
                //LastModifiedBy = 1,
                //LastModifiedOn = employess.LastModifiedOn,
                //Name = employess.Name,
                //PhoneNumber = employess.PhoneNumber, 
                #endregion

        }
        public int CreatedEmployee(CreatedEmployeeDto createEmployeeDto)

        {
            var employee = _mapper.Map<CreatedEmployeeDto, Employee>(createEmployeeDto);
            return _employeeRepositry.Add(employee);

        }

        public int UpdateEmployee(UpdatedEmployeeDto updateEmployeeDto)
        {
            var empMap = _mapper.Map<UpdatedEmployeeDto, Employee>(updateEmployeeDto);
            var Newemp = _employeeRepositry.Update(empMap);
            return Newemp;
        }

        ///soft Delete
        public bool DeleteEmployee(int id)
        {

            var employee = _employeeRepositry.GetById(id);
            if (employee is null) return false;
            else 
            {
                employee.IsDeleted = true;
                var updateEmp = _employeeRepositry.Update(employee);
                return updateEmp>0 ?true : false;
             }
        }

       

        
    }
}
