using HrManagement.Application.Dtos.Department;
using HrManagement.Domain.Entities;

namespace HrManagement.Application.Mapping
{
    public static class DepartmentMapping
    {
        public static IEnumerable<DepartmentDto> ToDepartmentDto(this IEnumerable<Department> departments)
        {
            return departments.Select(d => d.ToDepartmentDto());
        }

        public static DepartmentDto ToDepartmentDto(this Department department)
        {
            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                CreatedAt = department.CreatedAt,
                UpdatedAt = department.UpdatedAt
            };
        }
    }
}
