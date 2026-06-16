using HrManagement.Application.Dtos.Department;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.CreateDepartment
{
    public interface ICreateDepartmentUseCase
    {
        Task<Result<Guid>> ExecuteAsync(CreateDepartmentInput input, CancellationToken cancellationToken);
    }
}
