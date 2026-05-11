using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.RegisterEmployee
{
    public interface IRegisterEmployeeUseCase
    {
        Task<Result<Guid>> ExecuteAsync(RegisterEmployeeInput input, CancellationToken cancellationToken);
    }
}