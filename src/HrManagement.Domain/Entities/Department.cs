using HrManagement.Shared.Results;
using HrManagement.Domain.Errors;


namespace HrManagement.Domain.Entities
{
    public class Department : Entity<Guid>
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public ICollection<Employee> Employees { get; set; } = [];

        private Department() : base(Guid.NewGuid()) { }

        private Department(string name, string description) : base(Guid.NewGuid())
        {
            Name = name;
            Description = description;
        }

        public static Result<Department> Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure<Department>(DomainErrors.Department.NameIsRequired);
            if (string.IsNullOrWhiteSpace(description))
                return Result.Failure<Department>(DomainErrors.Department.DescriptionIsRequired);

            var trimmedName = name.Trim();
            var trimmedDescription = description.Trim();

            if (trimmedName.Length > 100)
                return Result.Failure<Department>(DomainErrors.Department.NameIsInvalid);
            if (trimmedDescription.Length > 500)
                return Result.Failure<Department>(DomainErrors.Department.DescriptionIsInvalid);

            return Result.Success(new Department(trimmedName, trimmedDescription));
        }

        public void Update(string? name, string? description)
        {
            Name = string.IsNullOrWhiteSpace(name) ? Name : name.Trim();
            Description = string.IsNullOrWhiteSpace(description) ? Description : description.Trim();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}