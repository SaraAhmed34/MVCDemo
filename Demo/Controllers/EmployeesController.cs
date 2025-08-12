using Demo.BusinessLogic.DataTransferObjects.EmployeeDtos;
using Demo.BusinessLogic.Services.InterFaces;
using Demo.DataAccess.Models.EmployeeModel;
using Demo.DataAccess.Models.Shared.Enums;
using Microsoft.AspNetCore.Mvc;


namespace Demo.Presentation.Controllers
{
    public class EmployeesController(IEmployeeService _employeeService,ILogger<Employee> _logger, IWebHostEnvironment environment) : Controller
    {
        public IActionResult Index()
        {
            var employee = _employeeService.GetAllEmployees();
            return View(employee);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }


        [HttpPost]
        //[ValidateAntiForgeryToken] //Action Filter
        public IActionResult create(CreatedEmployeeDto employeeDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int result =_employeeService.CreatedEmployee(employeeDto);
                    if (result > 0) 
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                       ModelState.AddModelError(string.Empty, "cant create employee ");
                    }
                }
                catch(Exception ex) 
                {
                    if (environment.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty,ex.Message);

                    }
                    else
                    {
                        _logger.LogError(ex.Message);
                    }
                }
            }
           
                return View(employeeDto);
        }
        #endregion

        #region Details
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var emp = _employeeService.GetEmployeeById(id.Value);
            return emp is null ? NotFound() : View(emp);
        }

        #endregion

        #region Edit 

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var emp = _employeeService.GetEmployeeById(id.Value);
            if (emp is null) return NotFound();
            var empDto = new UpdatedEmployeeDto
            {
                Address = emp.Address,
                Salary = emp.Salary,
                Age = emp.Age,
                Email = emp.Email,
                //EmployeeType=  Enum.Parse<EmployeeType>(emp.EmployeeType),
                //Gender = Enum.Parse<Gender>(emp.Gender),
                HiringDate = emp.HiringDate,
                Id = emp.Id,
                IsActive = emp.IsActive,
                Name = emp.Name,
                PhoneNumber = emp.PhoneNumber,
               
            };
            return View(empDto);

        }


        [HttpPost]
        public IActionResult Edit([FromRoute]int? id ,UpdatedEmployeeDto employeeDto)
        {
            if(!id.HasValue || id != employeeDto.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var result = _employeeService.UpdateEmployee(employeeDto);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "cant update");
                        return View(employeeDto);
                    }
                }
                catch (Exception ex)
                {
                    if (environment.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);

                    }
                    else
                    {
                        _logger.LogError(ex.Message);
                    }
                }
            }
            return View(employeeDto);
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(int id) 
        {
            if (id == 0) return BadRequest();
            try
            {
                var Deleted = _employeeService.DeleteEmployee(id);
                if (Deleted)
                    return RedirectToAction(nameof(Index));
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee is not Deleted");
                    return RedirectToAction(nameof(Delete), new { id = id });
                }
            }
            catch (Exception ex)
            {

                if (environment.IsDevelopment())
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    _logger.LogError(ex.Message);
                    return View("Error", ex);
                }
            }


        }
        



        #endregion



    }
}
