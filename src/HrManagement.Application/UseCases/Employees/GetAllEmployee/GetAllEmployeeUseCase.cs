using HrManagement.Application.Dtos.Employee;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Repositories;

namespace HrManagement.Application.UseCases.Employees.GetAllEmployee
{
    public class GetAllEmployeeUseCase : IGetAllEmployeeUseCase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public GetAllEmployeeUseCase(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IEnumerable<EmployeeDto>> ExecuteAsync(CancellationToken cancellationToken)
        {
            var employees = await _employeeRepository.GetAllAsync(cancellationToken);
            return employees.Select(e => e.ToEmployeeDto());
        }
    }

}