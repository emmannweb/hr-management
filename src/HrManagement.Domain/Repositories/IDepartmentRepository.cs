using HrManagement.Domain.Entities;

namespace HrManagement.Domain.Repositories
{
    public interface IDepartmentRepository
    {
        Task AddAsync(Department department, CancellationToken cancellationToken);
        Task<IEnumerable<Department>> GetAllAsync(CancellationToken cancellationToken);
        Task<(long totalCount, ICollection<Department> departments)> GetPaginatedAsync(int pageNumber, int pageSize, string? name, CancellationToken cancellationToken);
        Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Department department, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Department department, CancellationToken cancellationToken);
    }
}
