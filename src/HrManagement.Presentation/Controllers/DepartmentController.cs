using Asp.Versioning;
using HrManagement.Application.Dtos.Department;
using HrManagement.Application.UseCases.Departments.CreateDepartment;
using HrManagement.Application.UseCases.Departments.DeleteDepartment;
using HrManagement.Application.UseCases.Departments.GetAllDepartments;
using HrManagement.Application.UseCases.Departments.GetDepartmentById;
using HrManagement.Application.UseCases.Departments.GetDepartmentsPaginated;
using HrManagement.Application.UseCases.Departments.UpdateDepartment;
using HrManagement.Shared.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HrManagement.Presentation.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v1/departments")]
    public class DepartmentController : ApiController
    {
        public DepartmentController() { }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateDepartment(
            [FromServices] ICreateDepartmentUseCase createDepartmentUseCase,
            [FromBody] CreateDepartmentInput input,
            CancellationToken cancellationToken
        )
        {
            var result = await createDepartmentUseCase.ExecuteAsync(input, cancellationToken);

            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        [HttpGet("all")]
        [Authorize]
        [ProducesResponseType(typeof(IEnumerable<DepartmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllDepartments(
            [FromServices] IGetAllDepartmentsUseCase getAllDepartmentsUseCase,
            CancellationToken cancellationToken
        )
        {
            var result = await getAllDepartmentsUseCase.ExecuteAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet()]
        [Authorize]
        [ProducesResponseType(typeof(Paginated<DepartmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDepartmentsPaginated(
            [FromServices] IGetDepartmentsPaginatedUseCase getDepartmentsPaginatedUseCase,
            CancellationToken cancellationToken,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? name = null
        )
        {
            var result = await getDepartmentsPaginatedUseCase.ExecuteAsync(pageNumber, pageSize, name, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(DepartmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetDepartmentById(
            [FromServices] IGetDepartmentByIdUseCase getDepartmentByIdUseCase,
            Guid id,
            CancellationToken cancellationToken
        )
        {
            var result = await getDepartmentByIdUseCase.ExecuteAsync(id, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDepartment(
            [FromServices] IUpdateDepartmentUseCase updateDepartmentUseCase,
            Guid id,
            [FromBody] UpdateDepartmentInput input,
            CancellationToken cancellationToken
        )
        {
            var result = await updateDepartmentUseCase.ExecuteAsync(id, input, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDepartment(
            [FromServices] IDeleteDepartmentUseCase deleteDepartmentUseCase,
            Guid id,
            CancellationToken cancellationToken
        )
        {
            var result = await deleteDepartmentUseCase.ExecuteAsync(id, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }
    }
}
