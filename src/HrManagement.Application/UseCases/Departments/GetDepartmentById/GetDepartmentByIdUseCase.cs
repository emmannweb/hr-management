using HrManagement.Application.Dtos.Department;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.GetDepartmentById
{
    public class GetDepartmentByIdUseCase : IGetDepartmentByIdUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public GetDepartmentByIdUseCase(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<DepartmentDto>> ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var department = await _departmentRepository.GetByIdAsync(id, cancellationToken);

            if (department is null)
                return Result.Failure<DepartmentDto>(DomainErrors.Department.NotFound);

            return Result.Success(department.ToDepartmentDto());
        }
    }
}
