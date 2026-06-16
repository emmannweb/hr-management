using HrManagement.Application.Dtos.Employee;
using HrManagement.Domain.Entities;

namespace HrManagement.Application.Mapping
{
    public static class EmployeeMapping
    {
        public static IEnumerable<EmployeeDto> ToEmployeeDto(this IEnumerable<Employee> employees)
        {
            return employees.Select(e => e.ToEmployeeDto());
        }
        public static EmployeeDto ToEmployeeDto(this Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Position = employee.Position,
                Salary = employee.Salary,
                HireDate = employee.HireDate,
                Department = employee.Department?.ToDepartmentDto(),
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
        }
    }

}