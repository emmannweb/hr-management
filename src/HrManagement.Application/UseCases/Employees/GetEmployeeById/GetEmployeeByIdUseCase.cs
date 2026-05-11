using HrManagement.Application.Dtos.Employee;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.GetEmployeeById
{
    public class GetEmployeeByIdUseCase : IGetEmployeeByIdUseCase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public GetEmployeeByIdUseCase(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result<EmployeeDto?>> ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {

            var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
            if (employee == null)
                return Result.Failure<EmployeeDto?>(DomainErrors.Employee.NotFound);

            var employeeDto = employee.ToEmployeeDto();

            return Result.Success<EmployeeDto?>(employeeDto);
        }
    }
}

