using InterviewApi.Contracts;
using InterviewApi.Filters;
using Microsoft.AspNetCore.Mvc;

namespace InterviewApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[ServiceFilter(typeof(ActionLoggingFilter))]
    public class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        private readonly IEmployeeService _employeeService = employeeService;

        [HttpGet("{employeeId:int}")]
        public ActionResult<string> GetEmployeeName(int employeeId)
        {
            if(employeeId <= 0)
            {
                return BadRequest("EmployeeId cant be less than or equal to zero");
            } 

            string? emloyeeName = _employeeService.GetEmployeeName(employeeId);
            if(emloyeeName == null)
            {
                return NotFound("Employee corresponding to this EmployeeId doesnt Exist");
            }

            return emloyeeName;
        }
    }
}
