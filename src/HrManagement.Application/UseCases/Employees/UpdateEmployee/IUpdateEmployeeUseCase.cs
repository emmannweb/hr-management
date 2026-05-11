using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.UpdateEmployee
{
    public interface IUpdateEmployeeUseCase
    {
        Task<Result> ExecuteAsync(Guid id, UpdateEmployeeInput input, CancellationToken cancellationToken);
    }
}

