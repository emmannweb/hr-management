using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.RemoveEmployee
{
    public interface IRemoveEmployeeUseCase
    {
        Task<Result> ExecuteAsync(Guid id, CancellationToken cancellationToken);
    }
}

