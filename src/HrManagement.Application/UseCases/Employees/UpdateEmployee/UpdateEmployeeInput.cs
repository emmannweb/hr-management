namespace HrManagement.Application.UseCases.Employees.UpdateEmployee;

public record UpdateEmployeeInput
{
    public string? Name { get; set; }
    public string? Position { get; set; }
    public decimal? Salary { get; set; }

}
