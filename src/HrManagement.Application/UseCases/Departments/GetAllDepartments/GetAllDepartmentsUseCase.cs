using HrManagement.Application.Dtos.Department;
using HrManagement.Application.Mapping;
using HrManagement.Domain.Repositories;

namespace HrManagement.Application.UseCases.Departments.GetAllDepartments
{
    public class GetAllDepartmentsUseCase : IGetAllDepartmentsUseCase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public GetAllDepartmentsUseCase(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<DepartmentDto>> ExecuteAsync(CancellationToken cancellationToken)
        {
            var departments = await _departmentRepository.GetAllAsync(cancellationToken);
            return departments.ToDepartmentDto();
        }
    }
}
