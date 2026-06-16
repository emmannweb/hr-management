using HrManagement.Shared.Results;
using HrManagement.Domain.Errors;


namespace HrManagement.Domain.Entities
{

    public class Department : Entity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public ICollection<Employee> Employees { get; set; } = [];

        private Department(string name, string description)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            Name = name;
            Description = description;
        }

        public static Result<Department> Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Failure<Department>(DomainErrors.Department.NameIsRequired);
            if (name.Length > 100)
                return Result.Failure<Department>(DomainErrors.Department.NameIsInvalid);
            if (!string.IsNullOrWhiteSpace(description) && description.Length > 500)
                return Result.Failure<Department>(DomainErrors.Department.DescriptionIsInvalid);

            return Result.Success(new Department(name, description));
        }

        public void Update(string? name, string? description)
        {
            Name = string.IsNullOrWhiteSpace(name) ? Name : name;
            Description = string.IsNullOrWhiteSpace(description) ? Description : description;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}