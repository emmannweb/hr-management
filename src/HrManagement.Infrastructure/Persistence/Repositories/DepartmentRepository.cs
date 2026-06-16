using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HrManagement.Infrastructure.Persistence.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Department department, CancellationToken cancellationToken)
        {
            await _context.Departments.AddAsync(department, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Department>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Departments.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<(long totalCount, ICollection<Department> departments)> GetPaginatedAsync(
            int pageNumber,
            int pageSize,
            string? name,
            CancellationToken cancellationToken
        )
        {
            var query = _context.Departments.AsNoTracking();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(d => d.Name.ToLower().Contains(name.ToLower()));
            }

            var totalCount = await query.LongCountAsync(cancellationToken);

            var departments = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (totalCount, departments);
        }

        public async Task<Department?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Departments.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Department department, CancellationToken cancellationToken)
        {
            _context.Departments.Update(department);
            var affectedRows = await _context.SaveChangesAsync(cancellationToken);
            return affectedRows > 0;
        }

        public async Task<bool> DeleteAsync(Department department, CancellationToken cancellationToken)
        {
            _context.Departments.Remove(department);
            var affectedRows = await _context.SaveChangesAsync(cancellationToken);
            return affectedRows > 0;
        }
    }
}
