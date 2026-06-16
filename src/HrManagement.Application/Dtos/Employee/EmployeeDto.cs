using HrManagement.Application.Dtos.Department;

namespace HrManagement.Application.Dtos.Employee
{
    public record EmployeeDto : BaseDto
    {
        public required string Name { get; init; }
        public required string Position { get; init; }
        public required decimal Salary { get; init; }
        public required DateOnly HireDate { get; init; }
        public DepartmentDto? Department { get; init; }
    }
}