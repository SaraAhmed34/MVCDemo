using Demo.BusinessLogic.DataTransferObjects.DepartmentDto;
using Demo.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Factories
{
    static class DepartmentFactory
    {
        public static DepartmentDto ToDepartmentDto(this Department D)
        {
            return new DepartmentDto()
            {
                DeptId = D.Id,
                Name = D.Name,
                Description = D.Description,
                Code = D.Code,
                DateOfCreation = DateOnly.FromDateTime(D.CreadedOn)
            };
        }

        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department department)
        {
            return new DepartmentDetailsDto()
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                Code = department.Code,
                DateOfCreation = DateOnly.FromDateTime(department.CreadedOn),
            };
        }

       public static Department ToEntity(this CreatedDepartmentDto createdDepartmentDto )
        {
            return new Department()
            {
                Code = createdDepartmentDto.Code,
                Name = createdDepartmentDto.Name,
                Description = createdDepartmentDto.Description,
                CreadedOn =createdDepartmentDto.DateOfCreation.ToDateTime(new TimeOnly())
            };

              
        }

        public static Department ToEntity(this UpdatedDepartmentDto updatedDepartmentDto) 
        {
            return new Department()
            {
                Id= updatedDepartmentDto.Id,
                Name = updatedDepartmentDto.Name,
                Description = updatedDepartmentDto.Description,
                Code = updatedDepartmentDto.Code,
                CreadedOn = updatedDepartmentDto.DateOfCreation.ToDateTime(new TimeOnly())


            };
        }

    }
}
