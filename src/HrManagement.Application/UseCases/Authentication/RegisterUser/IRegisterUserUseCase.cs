using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Authentication.RegisterUser
{
    public interface IRegisterUserUseCase
    {
        Task<Result<Guid>> ExecuteAsync(RegisterUserInput input, CancellationToken cancellationToken);
    }
}
