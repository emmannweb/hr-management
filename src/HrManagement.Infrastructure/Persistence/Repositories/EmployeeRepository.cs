using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HrManagement.Infrastructure.Persistence.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Employee employee, CancellationToken cancellationToken)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Employee>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Employees.AsNoTracking().Include(e => e.Department).ToListAsync(cancellationToken);
        }

        public async Task<(long totalCount, ICollection<Employee> employees)> GetPaginatedAsync(
            int pageNumber,
            int pageSize,
            string? name,
            CancellationToken cancellationToken
            )
        {
            var query = _context.Employees.AsNoTracking().Include(e => e.Department).AsQueryable(); ;
            if (!string.IsNullOrEmpty(name))
            {
                // query = query.Where(e => e.Name.ToLower().Contains(name.ToLower()));
                query = query.Where(e => EF.Functions.ILike(e.Name, $"%{name}%"));
            }
            var totalCount = await query.LongCountAsync(cancellationToken);

            var employees = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (totalCount, employees);
        }

        public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Employees.AsNoTracking().Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateAsync(Employee employee, CancellationToken cancellationToken)
        {
            _context.Employees.Update(employee);
            var affectedRows = await _context.SaveChangesAsync(cancellationToken);
            return affectedRows > 0;
        }

        public async Task<bool> DeleteAsync(Employee employee, CancellationToken cancellationToken)
        {
            _context.Employees.Remove(employee);
            var affectedRows = await _context.SaveChangesAsync(cancellationToken);
            return affectedRows > 0;
        }

    }
}