using HrManagement.Domain.Entities;

namespace HrManagement.Domain.Repositories
{
    public interface IEmployeeRepository
    {
        Task AddAsync(Employee employee, CancellationToken cancellationToken);
        Task<IEnumerable<Employee>> GetAllAsync(CancellationToken cancellationToken);
        Task<(long totalCount, ICollection<Employee> employees)> GetPaginatedAsync(int pageNumber, int pageSize, string? name, CancellationToken cancellationToken);
        Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Employee employee, CancellationToken cancellationToken);
    }
}