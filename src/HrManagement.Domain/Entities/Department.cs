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
    }
}