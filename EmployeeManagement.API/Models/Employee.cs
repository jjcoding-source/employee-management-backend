namespace EmployeeManagement.API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }

        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;

        public DateTime JoinDate { get; set; }
        public string Status { get; set; } = "Active"; 

        public decimal? Salary { get; set; }

        public ApplicationUser? User { get; set; }
    }
}