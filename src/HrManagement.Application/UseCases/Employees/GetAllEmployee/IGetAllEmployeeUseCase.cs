using HrManagement.Application.Dtos.Employee;

namespace HrManagement.Application.UseCases.Employees.GetAllEmployee
{
    public interface IGetAllEmployeeUseCase
    {
        Task<IEnumerable<EmployeeDto>> ExecuteAsync(CancellationToken cancellationToken);
    }
}