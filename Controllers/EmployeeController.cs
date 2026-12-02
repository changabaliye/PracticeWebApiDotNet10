using InterviewApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace InterviewApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : Controller
    {
        private readonly IEmployee _employeeService;
        EmployeeController(IEmployee employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("id:int")]
        public ActionResult<string> GetEmployeeName(int employeeId)
        {
            try
            {
                return _employeeService.GetEmployeeName(employeeId);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
