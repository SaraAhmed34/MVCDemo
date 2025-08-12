using Demo.BusinessLogic.DataTransferObjects.DepartmentDto;
using Demo.BusinessLogic.Factories;
using Demo.BusinessLogic.Services.InterFaces;
using Demo.DataAccess.Models;
using Demo.DataAccess.Repositories.InterFaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.classes
{
    public class DepartmentService(IDepartmentRepository _departmentRepository) : IDepartmentService
    {
        //Get All Departments
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            var departments = _departmentRepository.GetAll();

            var departmentsToReturn = departments.Select(D => D.ToDepartmentDto());

            return departmentsToReturn;

        }

        //Get By Id
        public DepartmentDetailsDto GetDepartmentById(int id)
        {
            var department = _departmentRepository.GetById(id);

            if (department is null)
                return null;
            else
            {
                var departmentToReturn = department.ToDepartmentDetailsDto();
                return departmentToReturn;
            }
        }

        //Add new Department 
        public int CreateDepartment(CreatedDepartmentDto departmentDto)
        {
            var department = departmentDto.ToEntity();
            return _departmentRepository.Add(department);

        }

        //Update 
        public int UpdateDepartment(UpdatedDepartmentDto departmentDto)
        {
            var department = departmentDto.ToEntity();
            return _departmentRepository.Update(department);

        }

        //Delete 
        public bool DeleteDepartment(int id)
        {
            var dept = _departmentRepository.GetById(id);
            if (dept is null) return false;
            else
            {
                int result = _departmentRepository.Remove(dept);
                if (result < 0) return false;
                else return true;
                //return result >0 ?true : false;
            }



        }

    }
}

