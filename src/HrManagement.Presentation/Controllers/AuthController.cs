using Asp.Versioning;
using HrManagement.Application.Dtos.Auth;
using HrManagement.Application.UseCases.Authentication.LoginUser;
using HrManagement.Application.UseCases.Authentication.RegisterUser;
using Microsoft.AspNetCore.Mvc;

namespace HrManagement.Presentation.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v1/auth")]
    public class AuthController : ApiController
    {
        [HttpPost("register")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Register(
            [FromServices] IRegisterUserUseCase registerUserUseCase,
            [FromBody] RegisterUserInput input,
            CancellationToken cancellationToken
        )
        {
            var result = await registerUserUseCase.ExecuteAsync(input, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Login(
            [FromServices] ILoginUserUseCase loginUserUseCase,
            [FromBody] LoginUserInput input,
            CancellationToken cancellationToken
        )
        {
            var result = await loginUserUseCase.ExecuteAsync(input, cancellationToken);
            if (result.IsFailure)
                return HandleFailure(result);

            return Ok(result.Value);
        }
    }
}
