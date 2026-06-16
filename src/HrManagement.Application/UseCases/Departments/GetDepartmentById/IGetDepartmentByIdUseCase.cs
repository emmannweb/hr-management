using HrManagement.Application.Dtos.Department;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.GetDepartmentById
{
    public interface IGetDepartmentByIdUseCase
    {
        Task<Result<DepartmentDto>> ExecuteAsync(Guid id, CancellationToken cancellationToken);
    }
}
