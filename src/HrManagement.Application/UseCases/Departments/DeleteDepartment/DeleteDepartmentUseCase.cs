using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.DeleteDepartment
{
    public class DeleteDepartmentUseCase : IDeleteDepartmentUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public DeleteDepartmentUseCase(IDepartmentRepository departmentRepository, IEmployeeRepository employeeRepository)
        {
            _departmentRepository = departmentRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<Result> ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(id, cancellationToken);

            if (department is null)
                return Result.Failure(DomainErrors.Department.NotFound);

            if (department.Employees.Any())
                return Result.Failure(DomainErrors.Department.CannotDeleteDepartmentWithEmployees);

            var deleted = await _departmentRepository.DeleteAsync(department, cancellationToken);

            if (!deleted)
                return Result.Failure(DomainErrors.Department.RemoveFailed);

            return Result.Success();
        }
    }
}
