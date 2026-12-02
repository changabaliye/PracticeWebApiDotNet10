using InterviewApi.Contracts;

namespace InterviewApi.Services
{
    public class Employee : IEmployee
    {

        public string GetEmployeeName(int employeeId)
        {
            if(employeeId == 0)
            {
                throw new ArgumentException($"Employee for {employeeId} doesnt exist");
            }
            else
            {
                return "Chandransu Sekhar Satapathy";
            }
        }
    }
}
