using HrManagement.Application.Dtos.Department;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.GetDepartmentsPaginated
{
    public class GetDepartmentsPaginatedUseCase : IGetDepartmentsPaginatedUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public GetDepartmentsPaginatedUseCase(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<Result<Paginated<DepartmentDto>>> ExecuteAsync(int pageNumber, int pageSize, string? name, CancellationToken cancellationToken)
        {
            if (pageNumber < 1 || pageSize < 1)
                return Result.Failure<Paginated<DepartmentDto>>(DomainErrors.Commons.InvalidPagination);

            var (totalCount, departments) = await _departmentRepository.GetPaginatedAsync(pageNumber, pageSize, name, cancellationToken);

            var departmentDtos = departments.ToDepartmentDto().ToList();

            var paginated = new Paginated<DepartmentDto>(
                departmentDtos,
                totalCount,
                pageNumber,
                pageSize
            );

            return Result.Success(paginated);
        }
    }
}
