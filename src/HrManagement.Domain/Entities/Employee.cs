using HrManagement.Shared.Results;
using HrManagement.Domain.Errors;

namespace HrManagement.Domain.Entities
{
    public class Employee : Entity<Guid>
    {
        public Guid DepartmentId { get; private set; }
        public string Name { get; private set; }
        public string Position { get; private set; }
        public decimal Salary { get; private set; }
        public DateOnly HireDate { get; private set; }
        public virtual Department? Department { get; private set; }

        private Employee() : base(Guid.NewGuid()) { }

        private Employee(Guid departmentId, string name, string position, decimal salary, DateOnly hireDate) : base(Guid.NewGuid())
        {
            DepartmentId = departmentId;
            Name = name;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
        }

        public static Result<Employee> Create(
            Guid departmentId,
            string name,
            string position,
            decimal salary,
            DateOnly hireDate)
        {
            if (departmentId == Guid.Empty)
                return Result.Failure<Employee>(DomainErrors.Employee.DepartmentIsRequired);

            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure<Employee>(DomainErrors.Employee.NameIsRequired);

            if (string.IsNullOrWhiteSpace(position))
                return Result.Failure<Employee>(DomainErrors.Employee.PositionIsRequired);

            if (salary <= 0)
                return Result.Failure<Employee>(DomainErrors.Employee.SalaryMustBePositive);

            if (hireDate == default)
                return Result.Failure<Employee>(DomainErrors.Employee.HireDateIsRequired);

            return Result.Success(new Employee(
                departmentId,
                name.Trim(),
                position.Trim(),
                salary,
                hireDate));
        }

        public void Update(string? name, string? position, decimal? salary)
        {
            Name = string.IsNullOrWhiteSpace(name) ? Name : name.Trim();
            Position = string.IsNullOrWhiteSpace(position) ? Position : position.Trim();
            Salary = salary.HasValue && salary.Value > 0 ? salary.Value : Salary;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}