using HrManagement.Application.Dtos.Employee;

namespace HrManagement.Application.Dtos.Department
{
    public record DepartmentDto : BaseDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
