namespace PracticeWebApplication.Models
{
    public class Employee
    {
        public Guid EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Salary { get; set; }
        public string Department { get; set; }
    }
}
