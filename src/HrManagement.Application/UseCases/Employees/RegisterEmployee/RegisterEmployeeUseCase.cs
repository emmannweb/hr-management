using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;
using HrManagement.Domain.Entities;

namespace HrManagement.Application.UseCases.Employees.RegisterEmployee
{
    public class RegisterEmployeeUseCase : IRegisterEmployeeUseCase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public RegisterEmployeeUseCase(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result<Guid>> ExecuteAsync(RegisterEmployeeInput input, CancellationToken cancellationToken)
        {

            var employeeResult = Employee.Create(
                input.DepartmentId,
                input.Name,
                input.Position,
                input.Salary,
                input.HireDate
            );
            if (employeeResult.IsFailure)
                return Result.Failure<Guid>(employeeResult.Error);

            await _employeeRepository.AddAsync(employeeResult.Value, cancellationToken);

            return Result.Success<Guid>(employeeResult.Value.Id);

        }
    }
}