using HrManagement.Application.Dtos.Department;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.GetAllDepartments
{
    public interface IGetAllDepartmentsUseCase
    {
        Task<IEnumerable<DepartmentDto>> ExecuteAsync(CancellationToken cancellationToken);
    }
}
