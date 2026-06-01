using HrManagement.Application.Dtos.Auth;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Authentication.LoginUser
{
    public interface ILoginUserUseCase
    {
        Task<Result<AuthResponseDto>> ExecuteAsync(LoginUserInput input, CancellationToken cancellationToken);
    }
}
