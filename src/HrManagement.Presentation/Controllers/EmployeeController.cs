using Asp.Versioning;
using HrManagement.Application.Dtos.Employee;
using HrManagement.Application.UseCases.Employees.GetAllEmployee;
using HrManagement.Application.UseCases.Employees.GetEmployeeById;
using HrManagement.Application.UseCases.Employees.GetEmployeePaginated;
using HrManagement.Application.UseCases.Employees.RegisterEmployee;
using HrManagement.Application.UseCases.Employees.RemoveEmployee;
using HrManagement.Application.UseCases.Employees.UpdateEmployee;
using HrManagement.Shared.Results;
using Microsoft.AspNetCore.Mvc;

namespace HrManagement.Presentation.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v1/employees")]
    public class EmployeeController : ApiController
    {

        public EmployeeController() { }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RegisterEmployee(
            [FromServices] IRegisterEmployeeUseCase registerEmployeeUseCase,
            [FromBody] RegisterEmployeeInput input,
            CancellationToken cancellationToken
            )
        {
            var result = await registerEmployeeUseCase.ExecuteAsync(input, cancellationToken);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return Ok(result.Value);
        }


        [HttpGet("all")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllEmployees(
            [FromServices] IGetAllEmployeeUseCase getAllEmployeeUseCase,
            CancellationToken cancellationToken
            )
        {
            var result = await getAllEmployeeUseCase.ExecuteAsync(cancellationToken);
            return Ok(result);
        }


        [HttpGet()]
        [ProducesResponseType(typeof(Paginated<EmployeeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeePaginated(
            [FromServices] IGetEmployeePaginatedUseCase getEmployeePaginatedUseCase,
            CancellationToken cancellationToken,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? name = null
            )
        {
            var result = await getEmployeePaginatedUseCase.ExecuteAsync(pageNumber, pageSize, name, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeById(
            [FromServices] IGetEmployeeByIdUseCase getEmployeeByIdUseCase,
            Guid id,
            CancellationToken cancellationToken
            )
        {
            var result = await getEmployeeByIdUseCase.ExecuteAsync(id, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }


        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployee(
            [FromServices] IUpdateEmployeeUseCase updateEmployeeUseCase,
            Guid id,
            [FromBody] UpdateEmployeeInput input,
            CancellationToken cancellationToken
            )
        {
            var result = await updateEmployeeUseCase.ExecuteAsync(id, input, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveEmployee(
            [FromServices] IRemoveEmployeeUseCase removeEmployeeUseCase,
            Guid id,
            CancellationToken cancellationToken
            )
        {
            var result = await removeEmployeeUseCase.ExecuteAsync(id, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return NoContent();
        }
    }
}