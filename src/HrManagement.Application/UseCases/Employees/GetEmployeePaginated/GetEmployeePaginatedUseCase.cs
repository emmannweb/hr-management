using HrManagement.Application.Dtos.Employee;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.GetEmployeePaginated
{
    public class GetEmployeePaginatedUseCase : IGetEmployeePaginatedUseCase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public GetEmployeePaginatedUseCase(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result<Paginated<EmployeeDto>>> ExecuteAsync(int pageNumber, int pageSize, string? name, CancellationToken cancellationToken)
        {
            var (totalCount, employees) = await _employeeRepository.GetPaginatedAsync(pageNumber, pageSize, name, cancellationToken);
            var employeeDtos = employees.ToEmployeeDto();
            return Result.Success(new Paginated<EmployeeDto>(employeeDtos, totalCount, pageNumber, pageSize));
        }
    }
}