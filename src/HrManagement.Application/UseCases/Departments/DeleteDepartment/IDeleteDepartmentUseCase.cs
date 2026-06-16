using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.DeleteDepartment
{
    public interface IDeleteDepartmentUseCase
    {
        Task<Result> ExecuteAsync(Guid id, CancellationToken cancellationToken);
    }
}
