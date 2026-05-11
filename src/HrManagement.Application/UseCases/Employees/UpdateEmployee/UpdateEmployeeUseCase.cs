using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.UpdateEmployee
{
    public class UpdateEmployeeUseCase : IUpdateEmployeeUseCase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public UpdateEmployeeUseCase(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result> ExecuteAsync(Guid id, UpdateEmployeeInput input, CancellationToken cancellationToken)
        {
            var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
            if (employee == null)
                return Result.Failure(DomainErrors.Employee.NotFound);

            employee.Update(input.Name, input.Position, input.Salary);
            await _employeeRepository.UpdateAsync(employee, cancellationToken);

            return Result.Success();
        }
    }
}

