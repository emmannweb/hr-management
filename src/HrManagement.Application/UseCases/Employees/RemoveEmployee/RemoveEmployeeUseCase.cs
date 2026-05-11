using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Employees.RemoveEmployee
{
    public class RemoveEmployeeUseCase : IRemoveEmployeeUseCase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public RemoveEmployeeUseCase(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Result> ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
            if (employee == null)
                return Result.Failure(DomainErrors.Employee.NotFound);

            var success = await _employeeRepository.DeleteAsync(employee, cancellationToken);
            if (!success)
                return Result.Failure(DomainErrors.Employee.RemoveFailed);

            return Result.Success();
        }
    }
}


