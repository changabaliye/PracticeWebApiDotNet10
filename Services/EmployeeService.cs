using InterviewApi.Contracts;

namespace InterviewApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private Dictionary<int, string> employee = new() {
                {1, "John" },
                {2, "Jhantoo"},
                {3, "Jhansi"}
            };

        public string? GetEmployeeName(int employeeId)
        {
            return employee.TryGetValue(employeeId, out var employeeName) ? employeeName : null;
        }
    }
}
