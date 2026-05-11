namespace HrManagement.Application.UseCases.Employees.RegisterEmployee
{
    public record RegisterEmployeeInput
    {
        public required string Name { get; set; }
        public required string Position { get; set; }
        public required decimal Salary { get; set; }
        public required DateOnly HireDate { get; set; }
    }
}