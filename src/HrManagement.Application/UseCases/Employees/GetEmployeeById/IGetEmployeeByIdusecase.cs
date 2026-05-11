using HrManagement.Application.Dtos.Employee;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.GetEmployeeById
{
    public interface IGetEmployeeByIdUseCase
    {
        Task<Result<EmployeeDto?>> ExecuteAsync(Guid id, CancellationToken cancellationToken);
    }
}

