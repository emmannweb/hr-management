using HrManagement.Application.Dtos.Department;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.UpdateDepartment
{
    public class UpdateDepartmentUseCase : IUpdateDepartmentUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public UpdateDepartmentUseCase(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result> ExecuteAsync(Guid id, UpdateDepartmentInput input, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(id, cancellationToken);

            if (department is null)
                return Result.Failure(DomainErrors.Department.NotFound);

            department.Update(input.Name, input.Description);

            var updated = await _departmentRepository.UpdateAsync(department, cancellationToken);

            if (!updated)
                return Result.Failure(DomainErrors.Department.RemoveFailed);

            return Result.Success();
        }
    }
}
