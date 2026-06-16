using HrManagement.Application.Dtos.Department;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.CreateDepartment
{
    public class CreateDepartmentUseCase : ICreateDepartmentUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public CreateDepartmentUseCase(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<Guid>> ExecuteAsync(CreateDepartmentInput input, CancellationToken cancellationToken)
        {
            var departmentResult = Domain.Entities.Department.Create(input.Name, input.Description);

            if (departmentResult.IsFailure)
                return Result.Failure<Guid>(departmentResult.Error);

            await _departmentRepository.AddAsync(departmentResult.Value, cancellationToken);

            return Result.Success(departmentResult.Value.Id);
        }
    }
}
