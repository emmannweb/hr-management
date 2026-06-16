using HrManagement.Application.Dtos.Department;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Departments.GetDepartmentsPaginated
{
    public interface IGetDepartmentsPaginatedUseCase
    {
        Task<Result<Paginated<DepartmentDto>>> ExecuteAsync(int pageNumber, int pageSize, string? name, CancellationToken cancellationToken);
    }
}
