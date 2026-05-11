using HrManagement.Application.Dtos.Employee;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.GetEmployeePaginated
{
    public interface IGetEmployeePaginatedUseCase
    {
        Task<Result<Paginated<EmployeeDto>>> ExecuteAsync(int pageNumber, int pageSize, string? name, CancellationToken cancellationToken);
    }
}