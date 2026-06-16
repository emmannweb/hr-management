using HrManagement.Application.Dtos.Department;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.UpdateDepartment
{
    public interface IUpdateDepartmentUseCase
    {
        Task<Result> ExecuteAsync(Guid id, UpdateDepartmentInput input, CancellationToken cancellationToken);
    }
}
